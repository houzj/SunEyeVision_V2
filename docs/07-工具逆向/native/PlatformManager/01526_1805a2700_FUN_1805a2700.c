
void FUN_1805a2700(longlong *param_1,undefined8 *param_2,undefined8 *param_3)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  undefined8 *puVar4;
  longlong *plStackX_8;
  undefined8 *puStackX_10;
  undefined8 *puStackX_18;
  undefined8 uVar5;
  
  uVar5 = 0xfffffffffffffffe;
  puVar4 = *(undefined8 **)*param_1;
  plStackX_8 = param_1;
  puStackX_18 = param_3;
  while (puStackX_10 = param_2, param_2 != puStackX_18) {
    if (puVar4 == (undefined8 *)*param_1) goto code_r0x0001805a2770;
    FUN_1805a2cd0(param_1,puVar4,param_2 + 2);
    puVar4 = (undefined8 *)*puVar4;
    param_2 = (undefined8 *)*puStackX_10;
  }
code_r0x0001805a27ce:
  FUN_1805a2950(param_1,&plStackX_8,puVar4,*param_1,uVar5);
  return;
code_r0x0001805a2770:
  for (; puStackX_10 != puStackX_18; puStackX_10 = (undefined8 *)*puStackX_10) {
    lVar1 = *param_1;
    lVar2 = FUN_1805a3ce0();
    lVar3 = param_1[1];
    if (lVar3 == 0x3fffffffffffffe) {
      lVar3 = __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
    }
    param_1[1] = lVar3 + 1;
    *(longlong *)(lVar1 + 8) = lVar2;
    **(longlong **)(lVar2 + 8) = lVar2;
  }
  goto code_r0x0001805a27ce;
}

