
undefined8 *
FUN_1801b16c0(longlong *param_1,undefined8 *param_2,char param_3,undefined8 *param_4,
             undefined1 param_5)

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
  undefined8 *puVar10;
  undefined8 *puVar11;
  bool bVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  longlong *local_res8;
  undefined8 *local_res10;
  char local_res18;
  undefined8 *local_50;
  undefined8 local_48;
  
  local_48 = 0xfffffffffffffffe;
  puVar8 = (undefined8 *)*param_1;
  bVar12 = true;
  local_res8 = param_1;
  local_res10 = param_2;
  local_res18 = param_3;
  local_50 = puVar8;
  if (*(char *)((longlong)puVar8[1] + 0x19) == '\0') {
    uVar2 = param_4[2];
    uVar3 = param_4[3];
    puVar11 = (undefined8 *)puVar8[1];
    do {
      puVar8 = puVar11;
      puVar11 = puVar8 + 4;
      if (local_res18 == '\0') {
        uVar4 = puVar8[6];
        uVar14 = puVar8[7];
        puVar9 = puVar11;
        if (0xf < uVar14) {
          puVar9 = (undefined8 *)*puVar11;
        }
        puVar10 = param_4;
        if (0xf < uVar3) {
          puVar10 = (undefined8 *)*param_4;
        }
        uVar13 = uVar4;
        if (uVar2 < uVar4) {
          uVar13 = uVar2;
        }
        if (uVar13 == 0) {
          uVar6 = 0;
        }
        else {
          uVar6 = memcmp(puVar10,puVar9,uVar13);
        }
        if (uVar6 == 0) {
          if (uVar2 < uVar4) {
            uVar6 = 0xffffffff;
          }
          else {
            uVar6 = (uint)(uVar2 != uVar4);
          }
        }
        if ((int)uVar6 < 0) {
LAB_1801b18ae:
          bVar12 = true;
        }
        else {
          puVar9 = param_4;
          if (0xf < uVar3) {
            puVar9 = (undefined8 *)*param_4;
          }
          if (0xf < uVar14) {
            puVar11 = (undefined8 *)*puVar11;
          }
          uVar14 = uVar2;
          if (uVar4 < uVar2) {
            uVar14 = uVar4;
          }
          if (uVar14 == 0) {
            uVar6 = 0;
          }
          else {
            uVar6 = memcmp(puVar11,puVar9,uVar14);
          }
          if (uVar6 == 0) {
            if (uVar4 < uVar2) {
              uVar6 = 0xffffffff;
            }
            else {
              uVar6 = (uint)(uVar4 != uVar2);
            }
          }
          if ((-1 < (int)uVar6) && (*(int *)(param_4 + 4) < *(int *)(puVar8 + 8)))
          goto LAB_1801b18ae;
          bVar12 = false;
        }
      }
      else {
        puVar9 = param_4;
        if (0xf < uVar3) {
          puVar9 = (undefined8 *)*param_4;
        }
        uVar4 = puVar8[6];
        uVar14 = puVar8[7];
        puVar10 = puVar11;
        if (0xf < uVar14) {
          puVar10 = (undefined8 *)*puVar11;
        }
        uVar13 = uVar2;
        if (uVar4 < uVar2) {
          uVar13 = uVar4;
        }
        if (uVar13 == 0) {
          uVar6 = 0;
        }
        else {
          uVar6 = memcmp(puVar10,puVar9,uVar13);
        }
        if (uVar6 == 0) {
          if (uVar4 < uVar2) {
            uVar6 = 0xffffffff;
          }
          else {
            uVar6 = (uint)(uVar4 != uVar2);
          }
        }
        if ((int)uVar6 < 0) {
LAB_1801b17e9:
          bVar12 = true;
        }
        else {
          if (0xf < uVar14) {
            puVar11 = (undefined8 *)*puVar11;
          }
          puVar9 = param_4;
          if (0xf < uVar3) {
            puVar9 = (undefined8 *)*param_4;
          }
          uVar14 = uVar4;
          if (uVar2 < uVar4) {
            uVar14 = uVar2;
          }
          if (uVar14 == 0) {
            uVar6 = 0;
          }
          else {
            uVar6 = memcmp(puVar9,puVar11,uVar14);
          }
          if (uVar6 == 0) {
            if (uVar2 < uVar4) {
              uVar6 = 0xffffffff;
            }
            else {
              uVar6 = (uint)(uVar2 != uVar4);
            }
          }
          if ((-1 < (int)uVar6) && (*(int *)(puVar8 + 8) < *(int *)(param_4 + 4)))
          goto LAB_1801b17e9;
          bVar12 = false;
        }
        bVar12 = !bVar12;
      }
      if (bVar12 == false) {
        puVar11 = (undefined8 *)puVar8[2];
      }
      else {
        puVar11 = (undefined8 *)*puVar8;
      }
    } while (*(char *)((longlong)puVar11 + 0x19) == '\0');
  }
  puVar9 = local_res10;
  puVar11 = puVar8;
  if (bVar12 != false) {
    if (puVar8 == (undefined8 *)*local_50) {
      puVar8 = (undefined8 *)FUN_1801b0b90(local_res8,&local_res8,1,puVar8,param_4,param_5);
      *puVar9 = *puVar8;
      *(undefined1 *)(puVar9 + 1) = 1;
      return puVar9;
    }
    if (*(char *)((longlong)puVar8 + 0x19) == '\0') {
      puVar11 = (undefined8 *)*puVar8;
      if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar11[2] + 0x19);
        puVar10 = (undefined8 *)puVar11[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar10[2] + 0x19);
          puVar11 = puVar10;
          puVar10 = (undefined8 *)puVar10[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar8[1] + 0x19);
        puVar10 = (undefined8 *)puVar8[1];
        puVar11 = puVar8;
        while ((puVar5 = puVar10, cVar1 == '\0' && (puVar11 == (undefined8 *)*puVar5))) {
          cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar10 = (undefined8 *)puVar5[1];
          puVar11 = puVar5;
        }
        if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
          puVar11 = puVar5;
        }
      }
    }
    else {
      puVar11 = (undefined8 *)puVar8[2];
    }
  }
  iVar7 = FUN_180020a60(puVar11 + 4,param_4);
  if ((iVar7 < 0) ||
     ((iVar7 = FUN_180020a60(param_4,puVar11 + 4), -1 < iVar7 &&
      (*(int *)(puVar11 + 8) < *(int *)(param_4 + 4))))) {
    puVar8 = (undefined8 *)FUN_1801b0b90(local_res8,&local_50,bVar12,puVar8,param_4,param_5);
    *puVar9 = *puVar8;
    *(undefined1 *)(puVar9 + 1) = 1;
  }
  else {
    *puVar9 = puVar11;
    *(undefined1 *)(puVar9 + 1) = 0;
  }
  return puVar9;
}

