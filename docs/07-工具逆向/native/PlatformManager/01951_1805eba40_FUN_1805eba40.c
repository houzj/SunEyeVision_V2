
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805eba40(longlong param_1,undefined8 *param_2)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  undefined1 auStack_b8 [32];
  undefined1 *puStack_98;
  undefined8 *puStack_90;
  undefined4 uStack_78;
  undefined8 *puStack_70;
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
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  uStack_78 = 0;
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar1 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  puStack_70 = param_2;
  FUN_180577de0(&uStack_40,&UNK_1807c90ad,0);
  FUN_1806822a0();
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  FUN_180577de0(param_2,&UNK_1807c90ad,0);
  uStack_78 = 1;
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  FUN_180577de0(&uStack_60,&UNK_1807c90ad,0);
  puVar5 = &uStack_40;
  if (0xf < uStack_28) {
    puVar5 = (undefined1 *)CONCAT71(uStack_3f,uStack_40);
  }
  puStack_90 = (undefined8 *)CONCAT71(puStack_90._1_7_,1);
  puStack_98 = &uStack_60;
  iVar3 = FUN_1805de710(param_1,puVar5,uStack_30,uVar1);
  if (iVar3 == 0) {
    FUN_180682810();
  }
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    if (0xf < (ulonglong)param_2[3]) {
      param_2 = (undefined8 *)*param_2;
    }
    uVar4 = FUN_18057a310();
    puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,0x1c02);
    puStack_90 = param_2;
    FUN_18057a4b0(uVar4,2,&UNK_1807da2f0,&UNK_1807da310);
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
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_b8);
  return;
}

