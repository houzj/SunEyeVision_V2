
undefined8 *
FUN_1806c5ac0(longlong *param_1,undefined8 *param_2,char param_3,undefined8 *param_4,
             longlong param_5)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  uint uVar7;
  int iVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
  bool bVar13;
  undefined8 *puStack_38;
  undefined8 uStack_30;
  
  uStack_30 = 0xfffffffffffffffe;
  puVar9 = (undefined8 *)*param_1;
  bVar13 = true;
  puStack_38 = puVar9;
  if (*(char *)((longlong)puVar9[1] + 0x19) == '\0') {
    uVar2 = param_4[3];
    puVar11 = (undefined8 *)puVar9[1];
    do {
      puVar9 = puVar11;
      if (param_3 == '\0') {
        plVar10 = puVar9 + 4;
        uVar3 = puVar9[6];
        if (0xf < (ulonglong)puVar9[7]) {
          plVar10 = (longlong *)*plVar10;
        }
        uVar4 = param_4[2];
        puVar11 = param_4;
        if (0xf < uVar2) {
          puVar11 = (undefined8 *)*param_4;
        }
        uVar12 = uVar3;
        if (uVar4 < uVar3) {
          uVar12 = uVar4;
        }
        if (uVar12 == 0) {
          uVar7 = 0;
        }
        else {
          uVar7 = func_0x00018074660a(puVar11,plVar10);
        }
        if (uVar7 == 0) {
          if (uVar4 < uVar3) {
            uVar7 = 0xffffffff;
          }
          else {
            uVar7 = (uint)(uVar4 != uVar3);
          }
        }
        bVar13 = (int)uVar7 < 0;
      }
      else {
        plVar10 = puVar9 + 4;
        uVar3 = param_4[2];
        puVar11 = param_4;
        if (0xf < uVar2) {
          puVar11 = (undefined8 *)*param_4;
        }
        uVar4 = puVar9[6];
        if (0xf < (ulonglong)puVar9[7]) {
          plVar10 = (longlong *)*plVar10;
        }
        uVar12 = uVar3;
        if (uVar4 < uVar3) {
          uVar12 = uVar4;
        }
        if (uVar12 == 0) {
          uVar7 = 0;
        }
        else {
          uVar7 = func_0x00018074660a(plVar10,puVar11);
        }
        if (uVar7 == 0) {
          if (uVar4 < uVar3) {
            uVar7 = 0xffffffff;
          }
          else {
            uVar7 = (uint)(uVar4 != uVar3);
          }
        }
        bVar13 = -1 < (int)uVar7;
      }
      if (bVar13 == false) {
        puVar11 = (undefined8 *)puVar9[2];
      }
      else {
        puVar11 = (undefined8 *)*puVar9;
      }
    } while (*(char *)((longlong)puVar11 + 0x19) == '\0');
  }
  puVar11 = puVar9;
  if (bVar13 != false) {
    if (puVar9 == (undefined8 *)*puStack_38) {
      puVar9 = (undefined8 *)FUN_1806c4470(param_1,&puStack_38,1,puVar9,param_4,param_5);
      *param_2 = *puVar9;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
      puVar11 = (undefined8 *)*puVar9;
      if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar11[2] + 0x19);
        puVar6 = (undefined8 *)puVar11[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar6[2] + 0x19);
          puVar11 = puVar6;
          puVar6 = (undefined8 *)puVar6[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar9[1] + 0x19);
        puVar6 = (undefined8 *)puVar9[1];
        puVar11 = puVar9;
        while ((puVar5 = puVar6, cVar1 == '\0' && (puVar11 == (undefined8 *)*puVar5))) {
          cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar6 = (undefined8 *)puVar5[1];
          puVar11 = puVar5;
        }
        if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
          puVar11 = puVar5;
        }
      }
    }
    else {
      puVar11 = (undefined8 *)puVar9[2];
    }
  }
  iVar8 = FUN_1805b2b90(puVar11 + 4,param_4);
  if (iVar8 < 0) {
    puVar9 = (undefined8 *)FUN_1806c4470(param_1,&puStack_38,bVar13,puVar9,param_4,param_5);
    *param_2 = *puVar9;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    if (0xf < *(ulonglong *)(param_5 + 0x38)) {
      func_0x000180745cac(*(undefined8 *)(param_5 + 0x20));
    }
    *(undefined8 *)(param_5 + 0x38) = 0xf;
    *(undefined8 *)(param_5 + 0x30) = 0;
    *(undefined1 *)(param_5 + 0x20) = 0;
    func_0x000180745cac(param_5);
    *param_2 = puVar11;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

