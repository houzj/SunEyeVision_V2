
void FUN_18017d460(longlong *param_1,longlong param_2)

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
  if (*(char *)(param_1[3] + 0x29) == '\0') {
    FUN_1801937f0(param_2,&DAT_18021dc78);
  }
  uVar4 = *(undefined8 *)(param_1[3] + 8);
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 2;
  if (*(longlong *)(param_2 + 0x20) == DAT_1802b15e8) {
    FUN_180001ac0(param_2 + 0x20);
  }
  FUN_18001f7a0(*(undefined8 *)(param_2 + 0x20),uVar4,0,0xffffffffffffffff);
  if (*(char *)(param_1[4] + 0x29) == '\0') {
    FUN_1801938b0(param_2,&DAT_18021dc78);
  }
  uVar4 = *(undefined8 *)(param_1[4] + 8);
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 4;
  if (*(longlong *)(param_2 + 0x28) == DAT_1802b15e8) {
    FUN_180001ac0(param_2 + 0x28);
  }
  FUN_18001f7a0(*(undefined8 *)(param_2 + 0x28),uVar4,0,0xffffffffffffffff);
  lVar1 = param_1[5];
  lVar2 = FUN_1801c6f60();
  if (lVar1 != lVar2) {
    lVar1 = param_1[5];
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 8;
    if (*(longlong *)(param_2 + 0x30) == 0) {
      pvVar3 = operator_new(0x50);
      uVar4 = 0;
      if (pvVar3 != (void *)0x0) {
        uVar4 = FUN_1801b53c0(pvVar3);
      }
      *(undefined8 *)(param_2 + 0x30) = uVar4;
    }
    FUN_1801b93b0(*(undefined8 *)(param_2 + 0x30),lVar1);
  }
  if ((char)param_1[6] != '\0') {
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x10;
    *(undefined1 *)(param_2 + 0x38) = 1;
  }
  if (*(char *)((longlong)param_1 + 0x31) != '\0') {
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x20;
    *(undefined1 *)(param_2 + 0x39) = 1;
  }
  return;
}

