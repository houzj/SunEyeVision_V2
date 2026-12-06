
longlong FUN_1806c27b0(undefined8 param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  lVar2 = FUN_1806dee10();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  puVar1 = (undefined8 *)(lVar2 + 0x20);
  if (puVar1 != (undefined8 *)0x0) {
    *(undefined8 *)(lVar2 + 0x38) = 0xf;
    *(undefined8 *)(lVar2 + 0x30) = 0;
    *(undefined1 *)puVar1 = 0;
    if ((ulonglong)param_2[3] < 0x10) {
      if (param_2[2] + 1 != 0) {
        memmove(puVar1,param_2,param_2[2] + 1,param_4,uVar3);
      }
    }
    else {
      *puVar1 = *param_2;
      *param_2 = 0;
    }
    *(undefined8 *)(lVar2 + 0x30) = param_2[2];
    *(undefined8 *)(lVar2 + 0x38) = param_2[3];
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
  }
  return lVar2;
}

