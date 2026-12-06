
void FUN_180571410(undefined8 *param_1,longlong param_2)

{
  undefined1 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  if (param_2 == 0) {
    puVar1 = (undefined1 *)__2_YAPEAX_K_Z(0x20);
    if (puVar1 != (undefined1 *)0x0) {
      *(undefined8 *)(puVar1 + 0x18) = 0xf;
      *(undefined8 *)(puVar1 + 0x10) = 0;
      *puVar1 = 0;
    }
    *param_1 = puVar1;
  }
  else {
    puVar1 = (undefined1 *)__2_YAPEAX_K_Z();
    if (puVar1 == (undefined1 *)0x0) {
      puVar1 = (undefined1 *)0x0;
    }
    else {
      *(undefined8 *)(puVar1 + 0x18) = 0xf;
      *(undefined8 *)(puVar1 + 0x10) = 0;
      *puVar1 = 0;
      FUN_180577f30(puVar1,param_2,0,0xffffffffffffffff,uVar2);
    }
    *param_1 = puVar1;
  }
  return;
}

