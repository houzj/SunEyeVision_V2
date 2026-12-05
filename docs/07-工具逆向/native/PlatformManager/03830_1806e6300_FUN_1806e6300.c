
undefined1 * FUN_1806e6300(longlong param_1)

{
  undefined1 *puVar1;
  
  if (param_1 != 0) {
    puVar1 = (undefined1 *)FUN_1806f62a0(param_1,0x18085abe0,0x20);
    if (puVar1 == (undefined1 *)0x0) {
      puVar1 = (undefined1 *)0x0;
    }
    else {
      *(undefined8 *)(puVar1 + 0x18) = 0xf;
      *(undefined8 *)(puVar1 + 0x10) = 0;
      *puVar1 = 0;
    }
    FUN_1806f6240(param_1,puVar1,FUN_180577d70);
    return puVar1;
  }
  puVar1 = (undefined1 *)__2_YAPEAX_K_Z(0x20);
  if (puVar1 != (undefined1 *)0x0) {
    *(undefined8 *)(puVar1 + 0x18) = 0xf;
    *(undefined8 *)(puVar1 + 0x10) = 0;
    *puVar1 = 0;
    return puVar1;
  }
  return (undefined1 *)0x0;
}

