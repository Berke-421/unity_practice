            Vector3 direction = transform.forward * controller.directionY + transform.right * controller.directionX;

            // Ayağın altındaki yüzeyin normalini bul (isGrounded yok, direkt SphereCast sonucu).
            bool onSurface = Physics.SphereCast(
                rb.position + Vector3.up * 0.1f, // karakterin ayağına yakın bir noktadan başlat
                slopeCheckRadius, // karakterin taban yarıçapına yakın olmalı
                Vector3.down, // aşağı doğru bak
                out RaycastHit hit, // hit bilgisi al
                slopeCheckDistance, // ayaktan ne kadar aşağı bakılacak
                groundMask, // hangi layer'lar zemin sayılsın
                QueryTriggerInteraction.Ignore // trigger collider'ları yok say
            ); 

            slopeNormal = onSurface ? hit.normal : Vector3.up; // zeminin normalini al, yoksa yukarı bak.

            // Hareketi yüzey normaline göre projekte et: rampada inerken/çıkarken
            // karakter yüzeyden kopmadan, yüzeyi takip ederek kayar - zıplama/sekme oluşmaz.
            // iki vektörün çarpımı ile yüzeyin paralel yönünü buluyoruz.
            // böylece karakterin hareketi, yüzeyin eğimine göre ayarlanır ve daha doğal bir hareket sağlanır.
            Vector3 slopeAlignedDirection = Vector3.ProjectOnPlane(direction, slopeNormal).normalized;

            move = slopeAlignedDirection * speed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + move);
