
longlong * FUN_1806f93a0(longlong *param_1,longlong *param_2,undefined8 param_3,undefined8 *param_4)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  char cVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong lVar7;
  undefined1 auStackX_18 [8];
  undefined8 *puStackX_20;
  
  puStackX_20 = param_4;
  uVar4 = FUN_1806fa5a0(auStackX_18,param_3,param_3,param_4,0xfffffffffffffffe);
  uVar4 = param_1[7] & uVar4;
  if ((ulonglong)param_1[8] <= uVar4) {
    uVar4 = uVar4 + (-1 - ((ulonglong)param_1[7] >> 1));
  }
  puVar6 = (undefined8 *)*param_1;
  lVar7 = uVar4 * 0x10;
  if (*(undefined8 **)(lVar7 + param_1[3]) != puVar6) {
    puVar6 = (undefined8 *)**(undefined8 **)(lVar7 + 8 + param_1[3]);
  }
  do {
    if (puVar6 == *(undefined8 **)(lVar7 + param_1[3])) goto code_r0x0001806f9460;
    puVar6 = (undefined8 *)puVar6[1];
    cVar3 = FUN_1806f9fe0(param_3,puVar6 + 2);
  } while (cVar3 == '\0');
  cVar3 = FUN_1806f9fe0(puVar6 + 2,param_3);
  if (cVar3 == '\0') {
    puVar6 = (undefined8 *)*puVar6;
code_r0x0001806f9460:
    puVar2 = puStackX_20;
    puVar5 = (undefined8 *)*puStackX_20;
    if (puVar6 != puVar5) {
      *(undefined8 **)puStackX_20[1] = puVar5;
      *(undefined8 **)puVar5[1] = puVar6;
      *(undefined8 **)puVar6[1] = puStackX_20;
      uVar1 = puVar6[1];
      puVar6[1] = puVar5[1];
      puVar5[1] = puStackX_20[1];
      puStackX_20[1] = uVar1;
    }
    puVar5 = (undefined8 *)(param_1[3] + lVar7);
    if ((undefined8 *)*puVar5 == (undefined8 *)*param_1) {
      *puVar5 = puStackX_20;
      *(undefined8 **)(lVar7 + 8 + param_1[3]) = puStackX_20;
    }
    else if ((undefined8 *)*puVar5 == puVar6) {
      *puVar5 = puStackX_20;
    }
    else {
      puVar6 = *(undefined8 **)puVar5[1];
      puVar5[1] = puVar6;
      if (puVar6 != puStackX_20) {
        *(undefined8 *)(param_1[3] + 8 + lVar7) =
             *(undefined8 *)(*(longlong *)(param_1[3] + 8 + lVar7) + 8);
      }
    }
    FUN_1806fe840(param_1);
    *param_2 = (longlong)puVar2;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    FUN_1806fe900(param_1,puStackX_20);
    *param_2 = (longlong)puVar6;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

