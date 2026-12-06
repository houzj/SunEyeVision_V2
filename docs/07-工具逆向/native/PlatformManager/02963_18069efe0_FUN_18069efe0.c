
undefined8 * FUN_18069efe0(undefined8 param_1,undefined8 *param_2,undefined8 *param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong *plVar3;
  char cVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong *plStack_28;
  undefined8 uStack_20;
  
  uStack_20 = 0;
  plStack_28 = (longlong *)FUN_1805a1950(&plStack_28,0,0);
  FUN_18069e250(param_1,&plStack_28);
  FUN_18069e570();
  FUN_18069c060();
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    puVar6 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      puVar6 = (undefined8 *)*param_2;
    }
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,2,&UNK_1807ea788,&UNK_1807ea7b8,0xff,param_3,puVar6);
  }
  plVar3 = plStack_28;
  plVar1 = (longlong *)*plStack_28;
  *plStack_28 = (longlong)plStack_28;
  plStack_28[1] = (longlong)plStack_28;
  while (plVar1 != plVar3) {
    plVar2 = (longlong *)*plVar1;
    if (0xf < (ulonglong)plVar1[5]) {
      __3_YAXPEAX_Z(plVar1[2]);
    }
    plVar1[5] = 0xf;
    plVar1[4] = 0;
    *(undefined1 *)(plVar1 + 2) = 0;
    __3_YAXPEAX_Z(plVar1);
    plVar1 = plVar2;
  }
  __3_YAXPEAX_Z(plVar3);
  return param_2;
}

