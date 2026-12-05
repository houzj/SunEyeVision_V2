
longlong FUN_180092600(undefined8 param_1,undefined8 *param_2)

{
  int *piVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  lVar3 = FUN_18007f150(&DAT_1802b3b38);
  *(undefined2 *)(lVar3 + 0x18) = 0;
  if ((undefined8 *)(lVar3 + 0x20) != (undefined8 *)0x0) {
    *(undefined8 *)(lVar3 + 0x20) = *param_2;
    *(undefined8 *)(lVar3 + 0x28) = 0;
    *(undefined8 *)(lVar3 + 0x30) = 0;
    uVar2 = param_2[1];
    if (param_2[2] != 0) {
      LOCK();
      piVar1 = (int *)(param_2[2] + 8);
      *piVar1 = *piVar1 + 1;
      UNLOCK();
    }
    FUN_180015c40((undefined8 *)(lVar3 + 0x28),uVar2);
  }
  return lVar3;
}

