
undefined8 FUN_1800ecec0(longlong param_1,undefined4 *param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined8 *puVar8;
  int iVar9;
  uint uVar10;
  undefined8 uVar11;
  undefined8 *puVar12;
  longlong lVar13;
  undefined8 *puVar14;
  int iVar15;
  
  if (param_2 == (undefined4 *)0x0) {
    uVar11 = 0xe0000001;
  }
  else {
    iVar9 = _Mtx_lock(param_1 + 8);
    if (iVar9 != 0) {
      std::_Throw_C_error(iVar9);
    }
    *param_2 = *(undefined4 *)(param_1 + 0x10);
    if (*(int *)(param_1 + 0x10) == 2) {
      memset(param_2 + 1,0,0x8e04);
      uVar10 = Concurrency::details::_GetConcurrency();
      param_2[0x2383] = uVar10;
      iVar9 = param_2[0x2382];
      iVar15 = 0;
      puVar2 = *(undefined8 **)(param_1 + 0x18);
      puVar3 = (undefined8 *)*puVar2;
      while (puVar3 != puVar2) {
        if (iVar15 < iVar9) {
          iVar15 = iVar15 + 1;
        }
        else {
          lVar13 = 8;
          puVar4 = puVar3 + 4;
          puVar8 = (undefined8 *)(param_2 + (longlong)(int)param_2[1] * 0x11a + 2);
          do {
            puVar14 = puVar8;
            puVar12 = puVar4;
            uVar11 = puVar12[1];
            *puVar14 = *puVar12;
            puVar14[1] = uVar11;
            uVar11 = puVar12[3];
            puVar14[2] = puVar12[2];
            puVar14[3] = uVar11;
            uVar11 = puVar12[5];
            puVar14[4] = puVar12[4];
            puVar14[5] = uVar11;
            uVar11 = puVar12[7];
            puVar14[6] = puVar12[6];
            puVar14[7] = uVar11;
            uVar11 = puVar12[9];
            puVar14[8] = puVar12[8];
            puVar14[9] = uVar11;
            uVar11 = puVar12[0xb];
            puVar14[10] = puVar12[10];
            puVar14[0xb] = uVar11;
            uVar11 = puVar12[0xd];
            puVar14[0xc] = puVar12[0xc];
            puVar14[0xd] = uVar11;
            uVar11 = puVar12[0xf];
            puVar14[0xe] = puVar12[0xe];
            puVar14[0xf] = uVar11;
            lVar13 = lVar13 + -1;
            puVar4 = puVar12 + 0x10;
            puVar8 = puVar14 + 0x10;
          } while (lVar13 != 0);
          uVar11 = puVar12[0x11];
          puVar14[0x10] = puVar12[0x10];
          puVar14[0x11] = uVar11;
          uVar11 = puVar12[0x13];
          puVar14[0x12] = puVar12[0x12];
          puVar14[0x13] = uVar11;
          uVar11 = puVar12[0x15];
          puVar14[0x14] = puVar12[0x14];
          puVar14[0x15] = uVar11;
          uVar11 = puVar12[0x17];
          puVar14[0x16] = puVar12[0x16];
          puVar14[0x17] = uVar11;
          uVar5 = *(undefined4 *)((longlong)puVar12 + 0xc4);
          uVar6 = *(undefined4 *)(puVar12 + 0x19);
          uVar7 = *(undefined4 *)((longlong)puVar12 + 0xcc);
          *(undefined4 *)(puVar14 + 0x18) = *(undefined4 *)(puVar12 + 0x18);
          *(undefined4 *)((longlong)puVar14 + 0xc4) = uVar5;
          *(undefined4 *)(puVar14 + 0x19) = uVar6;
          *(undefined4 *)((longlong)puVar14 + 0xcc) = uVar7;
          uVar11 = puVar12[0x1b];
          puVar14[0x1a] = puVar12[0x1a];
          puVar14[0x1b] = uVar11;
          puVar14[0x1c] = puVar12[0x1c];
          param_2[1] = param_2[1] + 1;
          if (0x1f < (int)param_2[1]) break;
        }
        if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
          puVar4 = (undefined8 *)puVar3[2];
          if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
            cVar1 = *(char *)((longlong)*puVar4 + 0x19);
            puVar3 = puVar4;
            puVar4 = (undefined8 *)*puVar4;
            while (cVar1 == '\0') {
              cVar1 = *(char *)((longlong)*puVar4 + 0x19);
              puVar3 = puVar4;
              puVar4 = (undefined8 *)*puVar4;
            }
          }
          else {
            cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
            puVar8 = (undefined8 *)puVar3[1];
            puVar4 = puVar3;
            while ((puVar3 = puVar8, cVar1 == '\0' && (puVar4 == (undefined8 *)puVar3[2]))) {
              cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
              puVar8 = (undefined8 *)puVar3[1];
              puVar4 = puVar3;
            }
          }
        }
      }
    }
    iVar9 = _Mtx_unlock(param_1 + 8);
    if (iVar9 != 0) {
      std::_Throw_C_error(iVar9);
    }
    uVar11 = 0;
  }
  return uVar11;
}

