
longlong * FUN_1801a7a00(longlong *param_1,longlong *param_2,undefined8 param_3,undefined8 *param_4)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  char cVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong lVar7;
  undefined1 local_res18 [8];
  undefined8 *local_res20;
  
  local_res20 = param_4;
  uVar4 = FUN_1801a8c00(local_res18,param_3,param_3,param_4,0xfffffffffffffffe);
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
    if (puVar6 == *(undefined8 **)(lVar7 + param_1[3])) goto LAB_1801a7ac0;
    puVar6 = (undefined8 *)puVar6[1];
    cVar3 = FUN_1801a8640(param_3,puVar6 + 2);
  } while (cVar3 == '\0');
  cVar3 = FUN_1801a8640(puVar6 + 2,param_3);
  if (cVar3 == '\0') {
    puVar6 = (undefined8 *)*puVar6;
LAB_1801a7ac0:
    puVar2 = local_res20;
    puVar5 = (undefined8 *)*local_res20;
    if (puVar6 != puVar5) {
      *(undefined8 **)local_res20[1] = puVar5;
      *(undefined8 **)puVar5[1] = puVar6;
      *(undefined8 **)puVar6[1] = local_res20;
      uVar1 = puVar6[1];
      puVar6[1] = puVar5[1];
      puVar5[1] = local_res20[1];
      local_res20[1] = uVar1;
    }
    puVar5 = (undefined8 *)(param_1[3] + lVar7);
    if ((undefined8 *)*puVar5 == (undefined8 *)*param_1) {
      *puVar5 = local_res20;
      *(undefined8 **)(lVar7 + 8 + param_1[3]) = local_res20;
    }
    else if ((undefined8 *)*puVar5 == puVar6) {
      *puVar5 = local_res20;
    }
    else {
      puVar6 = *(undefined8 **)puVar5[1];
      puVar5[1] = puVar6;
      if (puVar6 != local_res20) {
        *(undefined8 *)(param_1[3] + 8 + lVar7) =
             *(undefined8 *)(*(longlong *)(param_1[3] + 8 + lVar7) + 8);
      }
    }
    FUN_1801acea0(param_1);
    *param_2 = (longlong)puVar2;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    FUN_1801acf60(param_1,local_res20);
    *param_2 = (longlong)puVar6;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

