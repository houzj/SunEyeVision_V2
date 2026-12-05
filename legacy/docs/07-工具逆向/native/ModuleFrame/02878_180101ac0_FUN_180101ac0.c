
longlong FUN_180101ac0(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  int *piVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  longlong lVar4;
  
  *(undefined8 *)(param_1 + 0x18) = 0;
  puVar2 = (undefined8 *)param_2[3];
  if (puVar2 == (undefined8 *)0x0) {
    *(undefined8 *)(param_1 + 0x18) = 0;
  }
  else {
    lVar4 = param_1;
    if (puVar2 != param_2) {
      lVar4 = 0;
    }
    uVar3 = (**(code **)*puVar2)(puVar2,lVar4,param_3,param_4,0xfffffffffffffffe);
    *(undefined8 *)(param_1 + 0x18) = uVar3;
  }
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  uVar3 = param_2[4];
  if (param_2[5] != 0) {
    LOCK();
    piVar1 = (int *)(param_2[5] + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40((undefined8 *)(param_1 + 0x20),uVar3);
  return param_1;
}

