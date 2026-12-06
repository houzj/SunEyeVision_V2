
undefined8 *
FUN_180091c70(longlong *param_1,undefined8 *param_2,char param_3,undefined8 *param_4,
             undefined1 param_5)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  uint uVar7;
  int iVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
  bool bVar13;
  longlong *local_res8;
  undefined8 *puVar14;
  undefined8 uVar15;
  
  uVar15 = 0xfffffffffffffffe;
  puVar9 = (undefined8 *)*param_1;
  bVar13 = true;
  local_res8 = param_1;
  puVar14 = puVar9;
  if (*(char *)((longlong)puVar9[1] + 0x19) == '\0') {
    uVar2 = param_4[2];
    uVar3 = param_4[3];
    puVar10 = (undefined8 *)puVar9[1];
    do {
      puVar9 = puVar10;
      if (param_3 == '\0') {
        puVar10 = puVar9 + 4;
        uVar4 = puVar9[6];
        if (0xf < (ulonglong)puVar9[7]) {
          puVar10 = (undefined8 *)*puVar10;
        }
        puVar11 = param_4;
        if (0xf < uVar3) {
          puVar11 = (undefined8 *)*param_4;
        }
        uVar12 = uVar4;
        if (uVar2 < uVar4) {
          uVar12 = uVar2;
        }
        if (uVar12 == 0) {
          uVar7 = 0;
        }
        else {
          uVar7 = memcmp(puVar11,puVar10,uVar12);
        }
        if (uVar7 == 0) {
          if (uVar2 < uVar4) {
            uVar7 = 0xffffffff;
          }
          else {
            uVar7 = (uint)(uVar2 != uVar4);
          }
        }
        bVar13 = (int)uVar7 < 0;
      }
      else {
        puVar10 = puVar9 + 4;
        puVar11 = param_4;
        if (0xf < uVar3) {
          puVar11 = (undefined8 *)*param_4;
        }
        uVar4 = puVar9[6];
        if (0xf < (ulonglong)puVar9[7]) {
          puVar10 = (undefined8 *)*puVar10;
        }
        uVar12 = uVar2;
        if (uVar4 < uVar2) {
          uVar12 = uVar4;
        }
        if (uVar12 == 0) {
          uVar7 = 0;
        }
        else {
          uVar7 = memcmp(puVar10,puVar11,uVar12);
        }
        if (uVar7 == 0) {
          if (uVar4 < uVar2) {
            uVar7 = 0xffffffff;
          }
          else {
            uVar7 = (uint)(uVar4 != uVar2);
          }
        }
        bVar13 = -1 < (int)uVar7;
      }
      if (bVar13 == false) {
        puVar10 = (undefined8 *)puVar9[2];
      }
      else {
        puVar10 = (undefined8 *)*puVar9;
      }
    } while (*(char *)((longlong)puVar10 + 0x19) == '\0');
  }
  plVar6 = local_res8;
  puVar10 = puVar9;
  if (bVar13 != false) {
    if (puVar9 == (undefined8 *)*puVar14) {
      puVar9 = (undefined8 *)
               FUN_1800921d0(local_res8,&local_res8,1,puVar9,param_4,param_5,puVar14,uVar15);
      *param_2 = *puVar9;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
      puVar10 = (undefined8 *)*puVar9;
      if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar10[2] + 0x19);
        puVar11 = (undefined8 *)puVar10[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar11[2] + 0x19);
          puVar10 = puVar11;
          puVar11 = (undefined8 *)puVar11[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar9[1] + 0x19);
        puVar11 = (undefined8 *)puVar9[1];
        puVar10 = puVar9;
        while ((puVar5 = puVar11, cVar1 == '\0' && (puVar10 == (undefined8 *)*puVar5))) {
          cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar11 = (undefined8 *)puVar5[1];
          puVar10 = puVar5;
        }
        if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
          puVar10 = puVar5;
        }
      }
    }
    else {
      puVar10 = (undefined8 *)puVar9[2];
    }
  }
  iVar8 = FUN_180020a60(puVar10 + 4,param_4);
  if (iVar8 < 0) {
    puVar9 = (undefined8 *)
             FUN_1800921d0(plVar6,&local_res8,bVar13,puVar9,param_4,param_5,puVar14,uVar15);
    *param_2 = *puVar9;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    *param_2 = puVar10;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

