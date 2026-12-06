
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e5fd0(longlong param_1)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  undefined1 auStack_b8 [32];
  undefined1 *puStack_98;
  undefined *puStack_90;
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
    puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,0x17b4);
    FUN_18057a4b0(uVar4,1,&UNK_1807d9180,&UNK_1807d9060);
  }
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar1 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_38 = 0xf;
  uStack_40 = 0;
  uStack_50 = 0;
  FUN_180577de0(&uStack_50,&UNK_1807c90ad,0);
  FUN_18068b880();
  uStack_58 = 0xf;
  uStack_60 = 0;
  uStack_70 = 0;
  FUN_180577de0(&uStack_70,&UNK_1807c90ad,0);
  puVar5 = &uStack_50;
  if (0xf < uStack_38) {
    puVar5 = (undefined1 *)CONCAT71(uStack_4f,uStack_50);
  }
  puStack_90 = (undefined *)CONCAT71(puStack_90._1_7_,1);
  puStack_98 = &uStack_70;
  iVar3 = FUN_1805de710(param_1,puVar5,uStack_40,uVar1);
  if (iVar3 == 0) {
    iVar3 = FUN_18068bf10();
    if (iVar3 == 0) {
      cVar2 = FUN_18057a5b0(0);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        puStack_90 = (undefined *)((ulonglong)puStack_90 & 0xffffffff00000000);
        puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,0x17c1);
        FUN_18057a4b0(uVar4,0,&UNK_1807d9128,&UNK_1807d9060);
      }
      goto code_r0x0001805e61a0;
    }
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 == '\0') goto code_r0x0001805e61a0;
    uVar4 = FUN_18057a310();
    puStack_90 = &UNK_1807d9158;
    puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,0x17bf);
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 == '\0') goto code_r0x0001805e61a0;
    uVar4 = FUN_18057a310();
    puStack_90 = &UNK_1807d59d8;
    puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,0x17bc);
  }
  FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807d9060);
code_r0x0001805e61a0:
  if (0xf < uStack_58) {
    __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
  }
  uStack_58 = 0xf;
  uStack_60 = 0;
  uStack_70 = 0;
  if (0xf < uStack_38) {
    __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_b8);
  return;
}

