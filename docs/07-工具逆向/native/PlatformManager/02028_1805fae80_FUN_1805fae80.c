
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805fae80(longlong param_1,byte *param_2)

{
  byte bVar1;
  undefined4 uVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined1 *puVar6;
  byte *pbVar7;
  undefined1 auStack_a8 [32];
  undefined1 *puStack_88;
  undefined *puStack_80;
  byte *pbStack_78;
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
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar2 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  FUN_180577de0(&uStack_40,&UNK_1807c90ad,0);
  FUN_1806962b0();
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  FUN_180577de0(&uStack_60,&UNK_1807c90ad,0);
  puVar6 = &uStack_40;
  if (0xf < uStack_28) {
    puVar6 = (undefined1 *)CONCAT71(uStack_3f,uStack_40);
  }
  puStack_80 = (undefined *)CONCAT71(puStack_80._1_7_,1);
  puStack_88 = &uStack_60;
  iVar4 = FUN_1805de710(param_1,puVar6,uStack_30,uVar2);
  if (iVar4 == 0) {
    pbVar7 = param_2 + 8;
    iVar4 = FUN_180696840();
    if (iVar4 == 0) {
      cVar3 = FUN_18057a5b0(2);
      if (cVar3 != '\0') {
        if (0xf < *(ulonglong *)(param_2 + 0x20)) {
          pbVar7 = *(byte **)pbVar7;
        }
        bVar1 = *param_2;
        uVar5 = FUN_18057a310();
        puStack_80 = (undefined *)CONCAT44(puStack_80._4_4_,(uint)bVar1);
        puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0x2872);
        pbStack_78 = pbVar7;
        FUN_18057a4b0(uVar5,2,&UNK_1807dc950,&UNK_1807dc9b8);
      }
      goto code_r0x0001805fb036;
    }
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 == '\0') goto code_r0x0001805fb036;
    uVar5 = FUN_18057a310();
    puStack_80 = &UNK_1807dc988;
    puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0x2871);
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 == '\0') goto code_r0x0001805fb036;
    uVar5 = FUN_18057a310();
    puStack_80 = &UNK_1807d59d8;
    puStack_88 = (undefined1 *)CONCAT44(puStack_88._4_4_,0x286f);
  }
  FUN_18057a4b0(uVar5,4,&UNK_1807cc748,&UNK_1807dc9b8);
code_r0x0001805fb036:
  if (0xf < uStack_48) {
    __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
  }
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_a8);
  return;
}

