
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180620ce0(undefined8 param_1,longlong param_2,int param_3,undefined4 param_4,
                  longlong *param_5,longlong param_6,longlong param_7,longlong *param_8)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined1 auStack_d8 [32];
  undefined4 *puStack_b8;
  undefined4 *puStack_b0;
  undefined8 *puStack_a8;
  undefined8 *puStack_a0;
  undefined4 uStack_98;
  undefined4 uStack_94;
  longlong *plStack_90;
  undefined8 uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined8 auStack_60 [2];
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  plStack_90 = param_8;
  cVar1 = FUN_18057a5b0(1);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    puStack_b8 = (undefined4 *)CONCAT44(puStack_b8._4_4_,0x10c7);
    FUN_18057a4b0(uVar3,1,&UNK_1807e02c8,&UNK_1807e02f0);
  }
  uStack_48 = 0xf;
  uStack_50 = 0;
  auStack_60[0]._0_1_ = 0;
  uStack_68 = 0xf;
  uStack_70 = 0;
  uStack_80 = 0;
  puVar8 = (undefined8 *)*param_5;
  puVar7 = puVar8;
  if (0xf < (ulonglong)puVar8[3]) {
    puVar7 = (undefined8 *)*puVar8;
  }
  if (0xf < (ulonglong)puVar8[3]) {
    puVar8 = (undefined8 *)*puVar8;
  }
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  lVar6 = -1;
  lVar4 = -1;
  do {
    lVar4 = lVar4 + 1;
  } while (*(char *)((longlong)puVar7 + lVar4) != '\0');
  lVar5 = -1;
  do {
    lVar5 = lVar5 + 1;
  } while (*(char *)((longlong)puVar8 + lVar5) != '\0');
  lVar5 = param_2 + 1 + lVar5;
  if (lVar5 == 0) {
    iVar2 = -0x1fffffff;
  }
  else {
    puStack_a0 = (undefined8 *)&uStack_80;
    puStack_a8 = auStack_60;
    puStack_b0 = &uStack_98;
    puStack_b8 = &uStack_94;
    iVar2 = FUN_1805d9760(0x180879580,lVar5,(param_3 - (int)lVar4) + -1,param_4);
    if (iVar2 == 0) {
      puStack_a8 = (undefined8 *)&uStack_80;
      if (0xf < uStack_68) {
        puStack_a8 = (undefined8 *)CONCAT71(uStack_7f,uStack_80);
      }
      puStack_b0 = (undefined4 *)auStack_60;
      if (0xf < uStack_48) {
        puStack_b0 = (undefined4 *)CONCAT71(auStack_60[0]._1_7_,(undefined1)auStack_60[0]);
      }
      puStack_b8 = (undefined4 *)CONCAT44(puStack_b8._4_4_,uStack_98);
      _snprintf(param_6,param_7 + -1,&UNK_1807e02b8,uStack_94);
      goto code_r0x000180620e9e;
    }
  }
  _snprintf(param_6,param_7 + -1,&UNK_1807d7c04,iVar2);
code_r0x000180620e9e:
  if (0xf < uStack_68) {
    __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
  }
  uStack_80 = 0;
  uStack_70 = 0;
  uStack_68 = 0xf;
  if (0xf < uStack_48) {
    __3_YAXPEAX_Z(CONCAT71(auStack_60[0]._1_7_,(undefined1)auStack_60[0]));
  }
  do {
    lVar6 = lVar6 + 1;
  } while (*(char *)(param_6 + lVar6) != '\0');
  *plStack_90 = lVar6;
  cVar1 = FUN_18057a5b0(1);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    puStack_b8 = (undefined4 *)CONCAT44(puStack_b8._4_4_,0x10da);
    FUN_18057a4b0(uVar3,1,&UNK_1807e03d0,&UNK_1807e02f0);
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_d8);
  return;
}

