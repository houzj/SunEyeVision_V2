
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805df580(longlong param_1,longlong param_2)

{
  undefined4 uVar1;
  undefined *puVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined1 *puVar6;
  undefined1 auStack_a8 [32];
  undefined1 *puStack_88;
  undefined *puStack_80;
  int iStack_78;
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
    cVar3 = FUN_18057a5b0(1);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0x10e9);
      FUN_18057a4b0(uVar5,1,&UNK_1807d78a0,&UNK_1807d78d0);
    }
    LOCK();
    *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
    UNLOCK();
    uVar1 = *(undefined4 *)(param_1 + 0x7d420);
    uStack_48 = 0xf;
    uStack_50 = 0;
    uStack_60 = 0;
    iVar4 = FUN_180668be0();
    if (iVar4 == 0) {
      uStack_28 = 0xf;
      uStack_30 = 0;
      uStack_40 = 0;
      FUN_180577de0(&uStack_40,&UNK_1807c90ad,0);
      puVar6 = &uStack_60;
      if (0xf < uStack_48) {
        puVar6 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
      }
      puStack_80 = (undefined *)((ulonglong)puStack_80 & 0xffffffffffffff00);
      puStack_88 = &uStack_40;
      iVar4 = FUN_1805de710(param_1,puVar6,uStack_50,uVar1);
      if (0xf < uStack_28) {
        __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
      }
      uStack_28 = 0xf;
      uStack_30 = 0;
      uStack_40 = 0;
    }
    else {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18057a310();
        puStack_80 = &UNK_1807d7880;
        puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0x10f2);
        FUN_18057a4b0(uVar5,4,&UNK_1807cc748,&UNK_1807d78d0);
      }
    }
    if (0xf < uStack_48) {
      __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
    }
    cVar3 = FUN_18057a5b0(2);
    if (cVar3 != '\0') {
      puVar2 = *(undefined **)(param_2 + 8);
      uVar5 = FUN_18057a310();
      puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0x10f7);
      puStack_80 = puVar2;
      iStack_78 = iVar4;
      FUN_18057a4b0(uVar5,2,&UNK_1807d79b0,&UNK_1807d78d0);
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_a8);
  return;
}

