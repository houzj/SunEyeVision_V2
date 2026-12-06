
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805dc480(longlong param_1,longlong param_2)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  uint uVar4;
  undefined8 uVar5;
  undefined1 *puVar6;
  undefined1 auStack_a8 [32];
  undefined1 *puStack_88;
  uint uStack_80;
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
  if (*(longlong *)(param_2 + 8) != 0) {
    cVar2 = FUN_18057a5b0(1);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0xc5c);
      FUN_18057a4b0(uVar5,1,&UNK_1807d6ff0,&UNK_1807d7020);
    }
    LOCK();
    *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
    UNLOCK();
    uVar1 = *(undefined4 *)(param_1 + 0x7d420);
    uStack_28 = 0xf;
    uStack_30 = 0;
    uStack_40 = 0;
    iVar3 = FUN_180663d80();
    if (iVar3 == 0) {
      uStack_48 = 0xf;
      uStack_50 = 0;
      uStack_60 = 0;
      FUN_180577de0(&uStack_60,&UNK_1807c90ad,0);
      puVar6 = &uStack_40;
      if (0xf < uStack_28) {
        puVar6 = (undefined1 *)CONCAT71(uStack_3f,uStack_40);
      }
      uStack_80 = uStack_80 & 0xffffff00;
      puStack_88 = &uStack_60;
      uVar4 = FUN_1805de710(param_1,puVar6,uStack_30,uVar1);
      if ((uVar4 != 0) && (cVar2 = FUN_18057a5b0(4), cVar2 != '\0')) {
        uVar5 = FUN_18057a310();
        puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0xc7a);
        uStack_80 = uVar4;
        FUN_18057a4b0(uVar5,4,&UNK_1807d7108,&UNK_1807d7020);
      }
      if (0xf < uStack_48) {
        __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
      }
      uStack_60 = 0;
      uStack_50 = 0;
      uStack_48 = 0xf;
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0xc73);
        FUN_18057a4b0(uVar5,4,&UNK_1807d7148,&UNK_1807d7020);
      }
    }
    if (0xf < uStack_28) {
      __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
    }
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0xc7f);
      FUN_18057a4b0(uVar5,2,&UNK_1807d70e0,&UNK_1807d7020);
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_a8);
  return;
}

