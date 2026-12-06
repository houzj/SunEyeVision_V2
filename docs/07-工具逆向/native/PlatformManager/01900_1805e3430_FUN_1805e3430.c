
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e3430(longlong param_1,undefined4 param_2,undefined4 param_3)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  undefined1 auStack_a8 [32];
  undefined1 *puStack_88;
  undefined *puStack_80;
  undefined4 uStack_78;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined8 uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    puStack_80 = (undefined *)CONCAT44(puStack_80._4_4_,param_2);
    puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0x13ac);
    uStack_78 = param_3;
    FUN_18057a4b0(uVar4,2,&UNK_1807d8650,&UNK_1807d8508);
  }
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar1 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  FUN_180577de0(&uStack_60,&UNK_1807c90ad,0);
  puStack_88 = &uStack_60;
  FUN_18066fb00();
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  FUN_180577de0(&uStack_40,&UNK_1807c90ad,0);
  puVar5 = &uStack_60;
  if (0xf < uStack_48) {
    puVar5 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
  }
  puStack_80 = (undefined *)((ulonglong)puStack_80 & 0xffffffffffffff00);
  puStack_88 = &uStack_40;
  iVar3 = FUN_1805de710(param_1,puVar5,uStack_50,uVar1);
  if (iVar3 == 0) {
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0x13b3);
      FUN_18057a4b0(uVar4,2,&UNK_1807d8620,&UNK_1807d8508);
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_80 = &UNK_1807d59d8;
      puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0x13b2);
      FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807d8508);
    }
  }
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
  }
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  if (0xf < uStack_48) {
    __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_a8);
  return;
}

