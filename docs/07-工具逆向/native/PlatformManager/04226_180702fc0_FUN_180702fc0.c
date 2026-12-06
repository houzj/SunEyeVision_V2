
undefined8 *
FUN_180702fc0(longlong *param_1,undefined8 *param_2,char param_3,undefined8 *param_4,
             undefined1 param_5)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  uint uVar8;
  int iVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  bool bVar14;
  ulonglong uVar15;
  ulonglong uVar16;
  longlong *plStackX_8;
  undefined8 *puStackX_10;
  char cStackX_18;
  undefined8 *puStack_50;
  undefined8 uStack_48;
  
  uStack_48 = 0xfffffffffffffffe;
  puVar10 = (undefined8 *)*param_1;
  bVar14 = true;
  plStackX_8 = param_1;
  puStackX_10 = param_2;
  cStackX_18 = param_3;
  puStack_50 = puVar10;
  if (*(char *)((longlong)puVar10[1] + 0x19) == '\0') {
    uVar2 = param_4[2];
    uVar3 = param_4[3];
    puVar12 = (undefined8 *)puVar10[1];
    do {
      puVar10 = puVar12;
      plVar13 = puVar10 + 4;
      if (cStackX_18 == '\0') {
        uVar4 = puVar10[6];
        uVar16 = puVar10[7];
        plVar11 = plVar13;
        if (0xf < uVar16) {
          plVar11 = (longlong *)*plVar13;
        }
        puVar12 = param_4;
        if (0xf < uVar3) {
          puVar12 = (undefined8 *)*param_4;
        }
        uVar15 = uVar4;
        if (uVar2 < uVar4) {
          uVar15 = uVar2;
        }
        if (uVar15 == 0) {
          uVar8 = 0;
        }
        else {
          uVar8 = func_0x00018074660a(puVar12,plVar11);
        }
        if (uVar8 == 0) {
          if (uVar2 < uVar4) {
            uVar8 = 0xffffffff;
          }
          else {
            uVar8 = (uint)(uVar2 != uVar4);
          }
        }
        if ((int)uVar8 < 0) {
code_r0x0001807031ae:
          bVar14 = true;
        }
        else {
          puVar12 = param_4;
          if (0xf < uVar3) {
            puVar12 = (undefined8 *)*param_4;
          }
          if (0xf < uVar16) {
            plVar13 = (longlong *)*plVar13;
          }
          uVar16 = uVar2;
          if (uVar4 < uVar2) {
            uVar16 = uVar4;
          }
          if (uVar16 == 0) {
            uVar8 = 0;
          }
          else {
            uVar8 = func_0x00018074660a(plVar13,puVar12);
          }
          if (uVar8 == 0) {
            if (uVar4 < uVar2) {
              uVar8 = 0xffffffff;
            }
            else {
              uVar8 = (uint)(uVar4 != uVar2);
            }
          }
          if ((-1 < (int)uVar8) && (*(int *)(param_4 + 4) < *(int *)(puVar10 + 8)))
          goto code_r0x0001807031ae;
          bVar14 = false;
        }
      }
      else {
        puVar12 = param_4;
        if (0xf < uVar3) {
          puVar12 = (undefined8 *)*param_4;
        }
        uVar4 = puVar10[6];
        uVar16 = puVar10[7];
        plVar11 = plVar13;
        if (0xf < uVar16) {
          plVar11 = (longlong *)*plVar13;
        }
        uVar15 = uVar2;
        if (uVar4 < uVar2) {
          uVar15 = uVar4;
        }
        if (uVar15 == 0) {
          uVar8 = 0;
        }
        else {
          uVar8 = func_0x00018074660a(plVar11,puVar12);
        }
        if (uVar8 == 0) {
          if (uVar4 < uVar2) {
            uVar8 = 0xffffffff;
          }
          else {
            uVar8 = (uint)(uVar4 != uVar2);
          }
        }
        if ((int)uVar8 < 0) {
code_r0x0001807030e9:
          bVar14 = true;
        }
        else {
          if (0xf < uVar16) {
            plVar13 = (longlong *)*plVar13;
          }
          puVar12 = param_4;
          if (0xf < uVar3) {
            puVar12 = (undefined8 *)*param_4;
          }
          uVar16 = uVar4;
          if (uVar2 < uVar4) {
            uVar16 = uVar2;
          }
          if (uVar16 == 0) {
            uVar8 = 0;
          }
          else {
            uVar8 = func_0x00018074660a(puVar12,plVar13);
          }
          if (uVar8 == 0) {
            if (uVar2 < uVar4) {
              uVar8 = 0xffffffff;
            }
            else {
              uVar8 = (uint)(uVar2 != uVar4);
            }
          }
          if ((-1 < (int)uVar8) && (*(int *)(puVar10 + 8) < *(int *)(param_4 + 4)))
          goto code_r0x0001807030e9;
          bVar14 = false;
        }
        bVar14 = !bVar14;
      }
      if (bVar14 == false) {
        puVar12 = (undefined8 *)puVar10[2];
      }
      else {
        puVar12 = (undefined8 *)*puVar10;
      }
    } while (*(char *)((longlong)puVar12 + 0x19) == '\0');
  }
  puVar6 = puStackX_10;
  puVar12 = puVar10;
  if (bVar14 != false) {
    if (puVar10 == (undefined8 *)*puStack_50) {
      puVar10 = (undefined8 *)FUN_180702490(plStackX_8,&plStackX_8,1,puVar10,param_4,param_5);
      *puVar6 = *puVar10;
      *(undefined1 *)(puVar6 + 1) = 1;
      return puVar6;
    }
    if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
      puVar12 = (undefined8 *)*puVar10;
      if (*(char *)((longlong)puVar12 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar12[2] + 0x19);
        puVar7 = (undefined8 *)puVar12[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar7[2] + 0x19);
          puVar12 = puVar7;
          puVar7 = (undefined8 *)puVar7[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar10[1] + 0x19);
        puVar7 = (undefined8 *)puVar10[1];
        puVar12 = puVar10;
        while ((puVar5 = puVar7, cVar1 == '\0' && (puVar12 == (undefined8 *)*puVar5))) {
          cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar7 = (undefined8 *)puVar5[1];
          puVar12 = puVar5;
        }
        if (*(char *)((longlong)puVar12 + 0x19) == '\0') {
          puVar12 = puVar5;
        }
      }
    }
    else {
      puVar12 = (undefined8 *)puVar10[2];
    }
  }
  iVar9 = FUN_1805b2b90(puVar12 + 4,param_4);
  if ((iVar9 < 0) ||
     ((iVar9 = FUN_1805b2b90(param_4,puVar12 + 4), -1 < iVar9 &&
      (*(int *)(puVar12 + 8) < *(int *)(param_4 + 4))))) {
    puVar10 = (undefined8 *)FUN_180702490(plStackX_8,&puStack_50,bVar14,puVar10,param_4,param_5);
    *puVar6 = *puVar10;
    *(undefined1 *)(puVar6 + 1) = 1;
  }
  else {
    *puVar6 = puVar12;
    *(undefined1 *)(puVar6 + 1) = 0;
  }
  return puVar6;
}

