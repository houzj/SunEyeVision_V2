
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f52f0(longlong param_1,undefined4 *param_2)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  undefined1 auStack_b8 [32];
  undefined1 *puStack_98;
  undefined *puStack_90;
  undefined4 uStack_88;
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
  cVar2 = FUN_18057a5b0(0);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,0x2435);
    FUN_18057a4b0(uVar4,0,&UNK_1807dba40,&UNK_1807dba60);
  }
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar1 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_38 = 0xf;
  uStack_40 = 0;
  uStack_50 = 0;
  FUN_180577de0(&uStack_50,&UNK_1807c90ad,0);
  FUN_180693090();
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
    iVar3 = FUN_180693600();
    if (iVar3 == 0) {
      cVar2 = FUN_18057a5b0(0);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        uStack_88 = 0;
        puStack_90 = (undefined *)CONCAT44(puStack_90._4_4_,*param_2);
        puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,0x2441);
        FUN_18057a4b0(uVar4,0,&UNK_1807dbb48,&UNK_1807dba60);
      }
      goto code_r0x0001805f54bf;
    }
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 == '\0') goto code_r0x0001805f54bf;
    uVar4 = FUN_18057a310();
    puStack_90 = &UNK_1807dba20;
    puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,0x243f);
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 == '\0') goto code_r0x0001805f54bf;
    uVar4 = FUN_18057a310();
    puStack_90 = &UNK_1807d59d8;
    puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,0x243c);
  }
  FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807dba60);
code_r0x0001805f54bf:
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

