
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f3910(undefined8 *param_1,longlong param_2)

{
  ulonglong *puVar1;
  byte *pbVar2;
  byte *pbVar3;
  int iVar4;
  ulonglong uVar5;
  byte bVar6;
  uint uVar7;
  longlong *plVar8;
  longlong lVar9;
  int iVar10;
  int *piVar11;
  undefined1 auStack_58 [32];
  undefined4 uStack_38;
  undefined8 *puStack_30;
  ulonglong uStack_28;
  
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  iVar10 = 0;
  uStack_38 = 0;
  puStack_30 = param_1;
  iVar4 = func_0x0001806e3770();
  if (0 < iVar4) {
    lVar9 = 0;
    do {
      piVar11 = (int *)(*(longlong *)*param_1 + lVar9);
      iVar4 = piVar11[1];
      if (iVar4 == 0) {
        uVar7 = *piVar11 << 3;
        uVar5 = (ulonglong)uVar7;
        if (*(int *)(param_2 + 0x10) < 5) {
          FUN_1806f8c00(param_2);
        }
        else {
          pbVar2 = *(byte **)(param_2 + 8);
          pbVar3 = pbVar2;
          while (bVar6 = (byte)uVar5, 0x7f < uVar7) {
            uVar5 = uVar5 >> 7;
            *pbVar3 = bVar6 | 0x80;
            pbVar3 = pbVar3 + 1;
            uVar7 = (uint)uVar5;
          }
          *pbVar3 = bVar6;
          iVar4 = ((int)pbVar3 - (int)pbVar2) + 1;
          *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar4;
          *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar4;
        }
        FUN_1806f8c70(param_2,*(undefined8 *)(piVar11 + 2));
      }
      else if (iVar4 == 1) {
        uVar7 = *piVar11 << 3 | 5;
        uVar5 = (ulonglong)uVar7;
        if (*(int *)(param_2 + 0x10) < 5) {
          FUN_1806f8c00(param_2);
          FUN_1806f8a10(param_2,piVar11[2]);
        }
        else {
          pbVar2 = *(byte **)(param_2 + 8);
          pbVar3 = pbVar2;
          while (bVar6 = (byte)uVar5, 0x7f < uVar7) {
            uVar5 = uVar5 >> 7;
            *pbVar3 = bVar6 | 0x80;
            pbVar3 = pbVar3 + 1;
            uVar7 = (uint)uVar5;
          }
          *pbVar3 = bVar6;
          iVar4 = ((int)pbVar3 - (int)pbVar2) + 1;
          *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar4;
          *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar4;
          FUN_1806f8a10(param_2,piVar11[2]);
        }
      }
      else if (iVar4 == 2) {
        uVar7 = *piVar11 << 3 | 1;
        uVar5 = (ulonglong)uVar7;
        if (*(int *)(param_2 + 0x10) < 5) {
          FUN_1806f8c00(param_2);
          FUN_1806f8a60(param_2,*(undefined8 *)(piVar11 + 2));
        }
        else {
          pbVar2 = *(byte **)(param_2 + 8);
          pbVar3 = pbVar2;
          while (bVar6 = (byte)uVar5, 0x7f < uVar7) {
            uVar5 = uVar5 >> 7;
            *pbVar3 = bVar6 | 0x80;
            pbVar3 = pbVar3 + 1;
            uVar7 = (uint)uVar5;
          }
          *pbVar3 = bVar6;
          iVar4 = ((int)pbVar3 - (int)pbVar2) + 1;
          *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar4;
          *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar4;
          FUN_1806f8a60(param_2,*(undefined8 *)(piVar11 + 2));
        }
      }
      else if (iVar4 == 3) {
        uVar7 = *piVar11 << 3 | 2;
        uVar5 = (ulonglong)uVar7;
        if (*(int *)(param_2 + 0x10) < 5) {
          FUN_1806f8c00(param_2);
        }
        else {
          pbVar2 = *(byte **)(param_2 + 8);
          pbVar3 = pbVar2;
          while (bVar6 = (byte)uVar5, 0x7f < uVar7) {
            uVar5 = uVar5 >> 7;
            *pbVar3 = bVar6 | 0x80;
            pbVar3 = pbVar3 + 1;
            uVar7 = (uint)uVar5;
          }
          *pbVar3 = bVar6;
          iVar4 = ((int)pbVar3 - (int)pbVar2) + 1;
          *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar4;
          *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar4;
        }
        uVar5 = *(ulonglong *)(*(longlong *)(piVar11 + 2) + 0x10);
        uVar7 = (uint)uVar5;
        if (*(int *)(param_2 + 0x10) < 5) {
          FUN_1806f8c00(param_2,uVar5 & 0xffffffff);
        }
        else {
          pbVar2 = *(byte **)(param_2 + 8);
          pbVar3 = pbVar2;
          while (bVar6 = (byte)uVar5, 0x7f < uVar7) {
            uVar5 = uVar5 >> 7 & 0x1ffffff;
            *pbVar3 = bVar6 | 0x80;
            pbVar3 = pbVar3 + 1;
            uVar7 = (uint)uVar5;
          }
          *pbVar3 = bVar6;
          iVar4 = ((int)pbVar3 - (int)pbVar2) + 1;
          *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar4;
          *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar4;
        }
        plVar8 = *(longlong **)(piVar11 + 2);
        puVar1 = (ulonglong *)(plVar8 + 2);
        if (0xf < (ulonglong)plVar8[3]) {
          plVar8 = (longlong *)*plVar8;
        }
        if (*(char *)(param_2 + 0x19) == '\0') {
          FUN_1806f8ae0(param_2,plVar8,*puVar1 & 0xffffffff);
        }
        else {
          FUN_1806f8990();
        }
      }
      else if (iVar4 == 4) {
        uVar7 = *piVar11 << 3 | 3;
        uVar5 = (ulonglong)uVar7;
        if (*(int *)(param_2 + 0x10) < 5) {
          FUN_1806f8c00(param_2);
        }
        else {
          pbVar2 = *(byte **)(param_2 + 8);
          pbVar3 = pbVar2;
          while (bVar6 = (byte)uVar5, 0x7f < uVar7) {
            uVar5 = uVar5 >> 7;
            *pbVar3 = bVar6 | 0x80;
            pbVar3 = pbVar3 + 1;
            uVar7 = (uint)uVar5;
          }
          *pbVar3 = bVar6;
          iVar4 = ((int)pbVar3 - (int)pbVar2) + 1;
          *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar4;
          *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar4;
        }
        FUN_1806f3910(*(undefined8 *)(piVar11 + 2),param_2);
        uVar7 = *piVar11 << 3 | 4;
        uVar5 = (ulonglong)uVar7;
        if (*(int *)(param_2 + 0x10) < 5) {
          FUN_1806f8c00(param_2);
        }
        else {
          pbVar2 = *(byte **)(param_2 + 8);
          pbVar3 = pbVar2;
          while (bVar6 = (byte)uVar5, 0x7f < uVar7) {
            uVar5 = uVar5 >> 7;
            *pbVar3 = bVar6 | 0x80;
            pbVar3 = pbVar3 + 1;
            uVar7 = (uint)uVar5;
          }
          *pbVar3 = bVar6;
          iVar4 = ((int)pbVar3 - (int)pbVar2) + 1;
          *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar4;
          *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar4;
        }
      }
      param_1 = puStack_30;
      iVar10 = iVar10 + 1;
      lVar9 = lVar9 + 0x10;
      iVar4 = func_0x0001806e3770(puStack_30);
    } while (iVar10 < iVar4);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_58);
  return;
}

