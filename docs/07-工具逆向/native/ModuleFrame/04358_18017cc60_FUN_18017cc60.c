
void FUN_18017cc60(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  void *pvVar3;
  undefined8 uVar4;
  
  lVar1 = *param_1;
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 1;
  lVar2 = *(longlong *)(param_2 + 0x18);
  if (lVar2 == DAT_1802b15e8) {
    FUN_180001ac0(param_2 + 0x18);
  }
  else if (lVar2 != lVar1) {
    FUN_180006470(lVar2,lVar1,0,0xffffffffffffffff,0xfffffffffffffffe);
  }
  lVar1 = param_1[2];
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 2;
  *(int *)(param_2 + 0x28) = (int)lVar1;
  lVar1 = param_1[4];
  lVar2 = FUN_1801c6ea0();
  if (lVar1 != lVar2) {
    lVar1 = param_1[4];
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 4;
    if (*(longlong *)(param_2 + 0x20) == 0) {
      pvVar3 = operator_new(0x50);
      uVar4 = 0;
      if (pvVar3 != (void *)0x0) {
        uVar4 = FUN_1801b5150(pvVar3);
      }
      *(undefined8 *)(param_2 + 0x20) = uVar4;
    }
    FUN_1801b9270(*(undefined8 *)(param_2 + 0x20),lVar1);
  }
  return;
}

