
undefined8 * FUN_1806ad3d0(longlong param_1)

{
  undefined8 *puVar1;
  longlong lVar2;
  
  puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x50);
  if (puVar1 != (undefined8 *)0x0) {
    lVar2 = -1;
    *(undefined4 *)((longlong)puVar1 + 0xc) = 0xffffffff;
    *(undefined4 *)(puVar1 + 1) = 0xffffffff;
    puVar1[2] = 0;
    puVar1[7] = 0x180879250;
    puVar1[3] = 0;
    puVar1[5] = 0;
    puVar1[6] = 0;
    puVar1[8] = 0;
    puVar1[9] = 0;
    *(undefined4 *)(puVar1 + 4) = 2;
    *puVar1 = &UNK_1807ec630;
    do {
      lVar2 = lVar2 + 1;
    } while (*(char *)(*(longlong *)(param_1 + 0x38) + 0x10 + lVar2) != '\0');
    FUN_1806aba90();
    puVar1[2] = *(undefined8 *)(param_1 + 0x10);
    puVar1[1] = *(undefined8 *)(param_1 + 8);
    return puVar1;
  }
  return (undefined8 *)0x0;
}

