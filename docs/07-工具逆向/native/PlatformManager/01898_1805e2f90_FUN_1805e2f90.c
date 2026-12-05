
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e2f90(longlong param_1)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  undefined1 auStack_b8 [32];
  undefined1 *puStack_98;
  undefined1 *puStack_90;
  undefined8 uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  undefined8 uStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  cVar2 = FUN_18057a5b0(1);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,4999);
    FUN_18057a4b0(uVar4,1,&UNK_1807d84e8,&UNK_1807d83d8);
  }
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar1 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_58 = 0xf;
  uStack_60 = 0;
  uStack_70 = 0;
  FUN_180577de0(&uStack_70,&UNK_1807c90ad,0);
  puStack_90 = &uStack_70;
  puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,uVar1);
  FUN_18066e8c0();
  uStack_38 = 0xf;
  uStack_40 = 0;
  uStack_50 = 0;
  FUN_180577de0(&uStack_50,&UNK_1807c90ad,0);
  puVar5 = &uStack_70;
  if (0xf < uStack_58) {
    puVar5 = (undefined1 *)CONCAT71(uStack_6f,uStack_70);
  }
  puStack_90 = (undefined1 *)((ulonglong)puStack_90 & 0xffffffffffffff00);
  puStack_98 = &uStack_50;
  iVar3 = FUN_1805de710(param_1,puVar5,uStack_60,uVar1);
  if (iVar3 == 0) {
    cVar2 = FUN_18057a5b0(1);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,0x138f);
      FUN_18057a4b0(uVar4,1,&UNK_1807d84c8,&UNK_1807d83d8);
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_90 = &UNK_1807d59d8;
      puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,0x138e);
      FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807d83d8);
    }
  }
  if (0xf < uStack_38) {
    __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
  }
  uStack_38 = 0xf;
  uStack_40 = 0;
  uStack_50 = 0;
  if (0xf < uStack_58) {
    __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_b8);
  return;
}

