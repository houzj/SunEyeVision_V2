
undefined2 * FUN_18063c390(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined1 auVar1 [16];
  int iVar2;
  undefined8 uVar3;
  undefined2 *puVar4;
  longlong lVar5;
  ulonglong uVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  undefined2 *puVar10;
  undefined4 auStackX_8 [2];
  undefined8 uStackX_10;
  undefined4 auStackX_20 [2];
  
  lVar5 = 0;
  auStackX_8[0] = 0;
  lVar7 = -1;
  do {
    lVar8 = lVar7;
    lVar7 = lVar8 + 1;
  } while (*(char *)(param_1 + lVar7) != '\0');
  lVar8 = lVar8 + 2;
  lVar7 = lVar8;
  uStackX_10 = param_2;
  lVar9 = param_1;
  while ((lVar7 != 0 && (iVar2 = _Mbrtowc(&uStackX_10,lVar9,lVar7,auStackX_8,param_3), 0 < iVar2)))
  {
    lVar5 = lVar5 + 1;
    lVar9 = lVar9 + iVar2;
    lVar7 = lVar7 - iVar2;
  }
  uVar6 = lVar5 + 1;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = uVar6;
  uVar3 = SUB168(ZEXT816(2) * auVar1,0);
  if (SUB168(ZEXT816(2) * auVar1,8) != 0) {
    uVar3 = 0xffffffffffffffff;
  }
  puVar4 = (undefined2 *)func_0x000180745af4(uVar3);
  auStackX_20[0] = 0;
  puVar10 = puVar4;
  while ((uVar6 != 0 && (iVar2 = _Mbrtowc(puVar10,param_1,lVar8,auStackX_20,param_3), 0 < iVar2))) {
    puVar10 = puVar10 + 1;
    param_1 = param_1 + iVar2;
    uVar6 = uVar6 - 1;
  }
  *puVar10 = 0;
  return puVar4;
}

