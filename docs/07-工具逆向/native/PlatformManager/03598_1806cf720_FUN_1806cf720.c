
void FUN_1806cf720(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  lVar1 = *param_1;
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 1;
  lVar2 = *(longlong *)(param_2 + 0x18);
  if (lVar2 == lRam000000018085ce30) {
    FUN_180571410(param_2 + 0x18);
  }
  else if (lVar2 != lVar1) {
    FUN_180577f30(lVar2,lVar1,0,0xffffffffffffffff,0xfffffffffffffffe);
  }
  if (*(char *)(param_1[3] + 0x29) == '\0') {
    FUN_1806e5180(param_2,&UNK_1807cfcb0);
  }
  uVar3 = *(undefined8 *)(param_1[3] + 8);
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 2;
  if (*(longlong *)(param_2 + 0x20) == lRam000000018085ce30) {
    FUN_180571410(param_2 + 0x20);
  }
  FUN_180581d00(*(undefined8 *)(param_2 + 0x20),uVar3,0,0xffffffffffffffff);
  if (*(char *)(param_1[4] + 0x29) == '\0') {
    FUN_1806e5240(param_2,&UNK_1807cfcb0);
  }
  uVar3 = *(undefined8 *)(param_1[4] + 8);
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 4;
  if (*(longlong *)(param_2 + 0x28) == lRam000000018085ce30) {
    FUN_180571410(param_2 + 0x28);
  }
  FUN_180581d00(*(undefined8 *)(param_2 + 0x28),uVar3,0,0xffffffffffffffff);
  lVar1 = param_1[5];
  lVar2 = FUN_180718ad0();
  if (lVar1 != lVar2) {
    lVar1 = param_1[5];
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 8;
    if (*(longlong *)(param_2 + 0x30) == 0) {
      lVar2 = func_0x000180745d1e(0x50);
      uVar3 = 0;
      if (lVar2 != 0) {
        uVar3 = FUN_180706df0(lVar2);
      }
      *(undefined8 *)(param_2 + 0x30) = uVar3;
    }
    FUN_18070ae20(*(undefined8 *)(param_2 + 0x30),lVar1);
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

