
undefined8 *
FUN_18064a380(longlong *param_1,undefined8 *param_2,undefined8 param_3,undefined8 *param_4,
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
  ulonglong uVar11;
  undefined8 *puVar12;
  bool bVar13;
  longlong *plStackX_8;
  
  puVar8 = (undefined8 *)*param_1;
  bVar13 = true;
  puVar12 = puVar8;
  plStackX_8 = param_1;
  if (*(char *)((longlong)puVar8[1] + 0x19) == '\0') {
    uVar2 = param_4[2];
    uVar3 = param_4[3];
    puVar9 = (undefined8 *)puVar8[1];
    do {
      puVar12 = puVar9;
      plVar10 = puVar12 + 4;
      uVar4 = puVar12[6];
      if (0xf < (ulonglong)puVar12[7]) {
        plVar10 = (longlong *)*plVar10;
      }
      puVar9 = param_4;
      if (0xf < uVar3) {
        puVar9 = (undefined8 *)*param_4;
      }
      uVar11 = uVar4;
      if (uVar2 < uVar4) {
        uVar11 = uVar2;
      }
      if (uVar11 == 0) {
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
        puVar9 = (undefined8 *)*puVar12;
      }
      else {
        puVar9 = (undefined8 *)puVar12[2];
      }
    } while (*(char *)((longlong)puVar9 + 0x19) == '\0');
  }
  plVar10 = plStackX_8;
  puVar9 = puVar12;
  if (bVar13 != false) {
    if (puVar12 == (undefined8 *)*puVar8) {
      puVar8 = (undefined8 *)FUN_18064a0b0(plStackX_8,&plStackX_8,1,puVar12);
      *param_2 = *puVar8;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar12 + 0x19) == '\0') {
      puVar9 = (undefined8 *)*puVar12;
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
        cVar1 = *(char *)((longlong)puVar12[1] + 0x19);
        puVar8 = (undefined8 *)puVar12[1];
        puVar9 = puVar12;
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
      puVar9 = (undefined8 *)puVar12[2];
    }
  }
  iVar7 = FUN_1805b2b90(puVar9 + 4,param_4);
  if (iVar7 < 0) {
    puVar8 = (undefined8 *)FUN_18064a0b0(plVar10,&plStackX_8,bVar13,puVar12);
    *param_2 = *puVar8;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    if (0xf < *(ulonglong *)(param_5 + 0x38)) {
      __3_YAXPEAX_Z(*(undefined8 *)(param_5 + 0x20));
    }
    *(undefined8 *)(param_5 + 0x38) = 0xf;
    *(undefined8 *)(param_5 + 0x30) = 0;
    *(undefined1 *)(param_5 + 0x20) = 0;
    __3_YAXPEAX_Z(param_5);
    *param_2 = puVar9;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

