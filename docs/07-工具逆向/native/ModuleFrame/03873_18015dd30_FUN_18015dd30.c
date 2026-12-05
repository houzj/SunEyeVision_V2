
void FUN_18015dd30(void)

{
  undefined8 *puVar1;
  
  puVar1 = malloc(0x1008);
  if (puVar1 != (undefined8 *)0x0) {
    puVar1[1] = 0xff0;
    *puVar1 = 0;
  }
  return;
}

