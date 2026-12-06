
undefined8 *
FUN_1806b93c0(longlong *param_1,undefined8 *param_2,undefined8 param_3,undefined8 *param_4,
             longlong param_5)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  uint uVar6;
  int iVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
  bool bVar13;
  longlong *plStackX_8;
  
  puVar8 = (undefined8 *)*param_1;
  bVar13 = true;
  puVar11 = puVar8;
  plStackX_8 = param_1;
  if (*(char *)((longlong)puVar8[1] + 0x19) == '\0') {
    uVar2 = param_4[2];
    uVar3 = param_4[3];
    puVar9 = (undefined8 *)puVar8[1];
    do {
      puVar11 = puVar9;
      plVar10 = puVar11 + 4;
      uVar4 = puVar11[6];
      if (0xf < (ulonglong)puVar11[7]) {
        plVar10 = (longlong *)*plVar10;
      }
      puVar9 = param_4;
      if (0xf < uVar3) {
        puVar9 = (undefined8 *)*param_4;
      }
      uVar12 = uVar4;
      if (uVar2 < uVar4) {
        uVar12 = uVar2;
      }
      if (uVar12 == 0) {
        uVar6 = 0;
      }
      else {
        uVar6 = func_0x00018074660a(puVar9,plVar10);
      }
      if (uVar6 == 0) {
        if (uVar2 < uVar4) {
          uVar6 = 0xffffffff;
        }
        else {
          uVar6 = (uint)(uVar2 != uVar4);
        }
      }
      bVar13 = (int)uVar6 < 0;
      if (bVar13) {
        puVar9 = (undefined8 *)*puVar11;
      }
      else {
        puVar9 = (undefined8 *)puVar11[2];
      }
    } while (*(char *)((longlong)puVar9 + 0x19) == '\0');
  }
  plVar10 = plStackX_8;
  puVar9 = puVar11;
  if (bVar13 != false) {
    if (puVar11 == (undefined8 *)*puVar8) {
      puVar8 = (undefined8 *)FUN_1806b9110(plStackX_8,&plStackX_8,1,puVar11);
      *param_2 = *puVar8;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
      puVar9 = (undefined8 *)*puVar11;
      if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar9[2] + 0x19);
        puVar8 = (undefined8 *)puVar9[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar8[2] + 0x19);
          puVar9 = puVar8;
          puVar8 = (undefined8 *)puVar8[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar11[1] + 0x19);
        puVar8 = (undefined8 *)puVar11[1];
        puVar9 = puVar11;
        while ((puVar5 = puVar8, cVar1 == '\0' && (puVar9 == (undefined8 *)*puVar5))) {
          cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar8 = (undefined8 *)puVar5[1];
          puVar9 = puVar5;
        }
        if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
          puVar9 = puVar5;
        }
      }
    }
    else {
      puVar9 = (undefined8 *)puVar11[2];
    }
  }
  iVar7 = FUN_1805b2b90(puVar9 + 4,param_4);
  if (iVar7 < 0) {
    puVar8 = (undefined8 *)FUN_1806b9110(plVar10,&plStackX_8,bVar13,puVar11);
    *param_2 = *puVar8;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    FUN_1806b95c0(param_5 + 0x20);
    __3_YAXPEAX_Z(param_5);
    *param_2 = puVar9;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

