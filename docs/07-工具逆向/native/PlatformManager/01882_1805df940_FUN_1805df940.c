
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805df940(longlong param_1,uint param_2,int param_3)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 *puVar4;
  undefined1 auStack_a8 [32];
  undefined1 *puStack_88;
  uint uStack_80;
  int iStack_78;
  undefined4 uStack_70;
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
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0x110a);
    FUN_18057a4b0(uVar3,2,&UNK_1807d7a48,&UNK_1807d7a68);
  }
  if ((param_2 - 20000 < 1000) || (param_3 - 20000U < 1000)) {
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0x110f);
      FUN_18057a4b0(uVar3,2,&UNK_1807d7a28,&UNK_1807d7a68);
    }
  }
  else {
    LOCK();
    *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
    UNLOCK();
    uVar2 = *(undefined4 *)(param_1 + 0x7d420);
    uStack_28 = 0xf;
    uStack_30 = 0;
    uStack_40 = 0;
    puStack_88 = &uStack_40;
    FUN_18066a790();
    uStack_48 = 0xf;
    uStack_50 = 0;
    uStack_60 = 0;
    FUN_180577de0(&uStack_60,&UNK_1807c90ad,0);
    puVar4 = &uStack_40;
    if (0xf < uStack_28) {
      puVar4 = (undefined1 *)CONCAT71(uStack_3f,uStack_40);
    }
    uStack_80 = uStack_80 & 0xffffff00;
    puStack_88 = &uStack_60;
    uVar2 = FUN_1805de710(param_1,puVar4,uStack_30,uVar2);
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0x1118);
      uStack_80 = param_2;
      iStack_78 = param_3;
      uStack_70 = uVar2;
      FUN_18057a4b0(uVar3,2,&UNK_1807d79f8,&UNK_1807d7a68);
    }
    if (0xf < uStack_48) {
      __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
    }
    uStack_48 = 0xf;
    uStack_50 = 0;
    uStack_60 = 0;
    if (0xf < uStack_28) {
      __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_a8);
  return;
}

