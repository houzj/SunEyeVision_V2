
undefined8 *
FUN_1806c5eb0(longlong *param_1,undefined8 *param_2,char param_3,ulonglong *param_4,
             undefined1 param_5)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  bool bVar7;
  undefined8 *puVar8;
  undefined1 auStackX_8 [8];
  
  puVar5 = (undefined8 *)*param_1;
  bVar7 = true;
  puVar8 = puVar5;
  if (*(char *)((longlong)puVar5[1] + 0x19) == '\0') {
    uVar2 = *param_4;
    puVar6 = (undefined8 *)puVar5[1];
    do {
      puVar8 = puVar6;
      uVar3 = puVar8[4];
      if (param_3 == '\0') {
        if ((uVar3 <= uVar2) && ((uVar3 < uVar2 || (*(int *)(puVar8 + 5) <= (int)param_4[1])))) {
          bVar7 = false;
          goto code_r0x0001806c5f3f;
        }
        bVar7 = true;
code_r0x0001806c5f48:
        puVar6 = (undefined8 *)*puVar8;
      }
      else {
        if ((uVar3 < uVar2) || ((uVar3 <= uVar2 && (*(int *)(puVar8 + 5) < (int)param_4[1])))) {
          bVar7 = true;
        }
        else {
          bVar7 = false;
        }
        bVar7 = !bVar7;
        if (bVar7) goto code_r0x0001806c5f48;
code_r0x0001806c5f3f:
        puVar6 = (undefined8 *)puVar8[2];
      }
    } while (*(char *)((longlong)puVar6 + 0x19) == '\0');
  }
  puVar6 = puVar8;
  if (bVar7 != false) {
    if (puVar8 == (undefined8 *)*puVar5) {
      puVar5 = (undefined8 *)
               FUN_1806c4a10(param_1,auStackX_8,1,puVar8,param_4,param_5,0xfffffffffffffffe);
      *param_2 = *puVar5;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar8 + 0x19) == '\0') {
      puVar6 = (undefined8 *)*puVar8;
      if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar6[2] + 0x19);
        puVar5 = (undefined8 *)puVar6[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar5[2] + 0x19);
          puVar6 = puVar5;
          puVar5 = (undefined8 *)puVar5[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar8[1] + 0x19);
        puVar5 = (undefined8 *)puVar8[1];
        puVar6 = puVar8;
        while ((puVar4 = puVar5, cVar1 == '\0' && (puVar6 == (undefined8 *)*puVar4))) {
          cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar5 = (undefined8 *)puVar4[1];
          puVar6 = puVar4;
        }
        if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
          puVar6 = puVar4;
        }
      }
    }
    else {
      puVar6 = (undefined8 *)puVar8[2];
    }
  }
  if (((ulonglong)puVar6[4] < *param_4) ||
     (((ulonglong)puVar6[4] <= *param_4 && (*(int *)(puVar6 + 5) < (int)param_4[1])))) {
    puVar5 = (undefined8 *)
             FUN_1806c4a10(param_1,auStackX_8,bVar7,puVar8,param_4,param_5,0xfffffffffffffffe);
    *param_2 = *puVar5;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    *param_2 = puVar6;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

