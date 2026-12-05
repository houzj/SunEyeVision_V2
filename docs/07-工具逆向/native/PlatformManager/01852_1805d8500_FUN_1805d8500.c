
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d8500(longlong param_1,longlong param_2)

{
  undefined4 uVar1;
  char cVar2;
  uint uVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  undefined1 auStack_98 [32];
  undefined1 *puStack_78;
  uint uStack_70;
  undefined8 uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  longlong lStack_40;
  ulonglong uStack_38;
  undefined1 uStack_30;
  undefined7 uStack_2f;
  undefined8 uStack_20;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  if (*(longlong *)(param_2 + 8) != 0) {
    cVar2 = FUN_18057a5b0(0);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_78 = (undefined1 *)CONCAT44(puStack_78._4_4_,0x644);
      FUN_18057a4b0(uVar4,0,&UNK_1807d6368,&UNK_1807d6398);
    }
    LOCK();
    *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
    UNLOCK();
    uVar1 = *(undefined4 *)(param_1 + 0x7d420);
    uStack_38 = 0xf;
    lStack_40 = 0;
    uStack_50 = 0;
    FUN_180577de0(&uStack_50,&UNK_1807c90ad,0);
    uVar3 = FUN_180662ee0();
    if (uVar3 == 0) {
      if (lStack_40 != 0) {
        uStack_18 = 0xf;
        uStack_20 = 0;
        uStack_30 = 0;
        FUN_180577de0(&uStack_30,&UNK_1807c90ad,0);
        puVar5 = &uStack_50;
        if (0xf < uStack_38) {
          puVar5 = (undefined1 *)CONCAT71(uStack_4f,uStack_50);
        }
        uStack_70 = uStack_70 & 0xffffff00;
        puStack_78 = &uStack_30;
        uVar3 = FUN_1805de710(param_1,puVar5,lStack_40,uVar1);
        if (0xf < uStack_18) {
          __3_YAXPEAX_Z(CONCAT71(uStack_2f,uStack_30));
        }
      }
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        puStack_78 = (undefined1 *)CONCAT44(puStack_78._4_4_,0x64f);
        FUN_18057a4b0(uVar4,4,&UNK_1807d6348,&UNK_1807d6398);
      }
    }
    if (0xf < uStack_38) {
      __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
    }
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_78 = (undefined1 *)CONCAT44(puStack_78._4_4_,0x65a);
      uStack_70 = uVar3;
      FUN_18057a4b0(uVar4,2,&UNK_1807d6308,&UNK_1807d6398);
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_98);
  return;
}

