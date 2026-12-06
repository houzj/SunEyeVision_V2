
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180657f90(longlong param_1,undefined4 param_2,undefined8 *param_3,longlong *param_4)

{
  longlong lVar1;
  char *pcVar2;
  longlong lVar3;
  char cVar4;
  longlong lVar5;
  undefined8 uVar6;
  undefined *puVar7;
  longlong *plVar8;
  longlong *plVar9;
  longlong *plVar10;
  undefined1 auStack_108 [32];
  undefined *puStack_e8;
  longlong *plStack_e0;
  longlong lStack_d8;
  undefined8 uStack_d0;
  char acStack_c8 [128];
  ulonglong uStack_48;
  
  uStack_d0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  acStack_c8[0] = '\0';
  acStack_c8[1] = '\0';
  acStack_c8[2] = '\0';
  acStack_c8[3] = '\0';
  acStack_c8[4] = '\0';
  acStack_c8[5] = '\0';
  acStack_c8[6] = '\0';
  acStack_c8[7] = '\0';
  acStack_c8[8] = '\0';
  acStack_c8[9] = '\0';
  acStack_c8[10] = '\0';
  acStack_c8[0xb] = '\0';
  acStack_c8[0xc] = '\0';
  acStack_c8[0xd] = '\0';
  acStack_c8[0xe] = '\0';
  acStack_c8[0xf] = '\0';
  acStack_c8[0x10] = '\0';
  acStack_c8[0x11] = '\0';
  acStack_c8[0x12] = '\0';
  acStack_c8[0x13] = '\0';
  acStack_c8[0x14] = '\0';
  acStack_c8[0x15] = '\0';
  acStack_c8[0x16] = '\0';
  acStack_c8[0x17] = '\0';
  acStack_c8[0x18] = '\0';
  acStack_c8[0x19] = '\0';
  acStack_c8[0x1a] = '\0';
  acStack_c8[0x1b] = '\0';
  acStack_c8[0x1c] = '\0';
  acStack_c8[0x1d] = '\0';
  acStack_c8[0x1e] = '\0';
  acStack_c8[0x1f] = '\0';
  acStack_c8[0x20] = '\0';
  acStack_c8[0x21] = '\0';
  acStack_c8[0x22] = '\0';
  acStack_c8[0x23] = '\0';
  acStack_c8[0x24] = '\0';
  acStack_c8[0x25] = '\0';
  acStack_c8[0x26] = '\0';
  acStack_c8[0x27] = '\0';
  acStack_c8[0x28] = '\0';
  acStack_c8[0x29] = '\0';
  acStack_c8[0x2a] = '\0';
  acStack_c8[0x2b] = '\0';
  acStack_c8[0x2c] = '\0';
  acStack_c8[0x2d] = '\0';
  acStack_c8[0x2e] = '\0';
  acStack_c8[0x2f] = '\0';
  acStack_c8[0x30] = '\0';
  acStack_c8[0x31] = '\0';
  acStack_c8[0x32] = '\0';
  acStack_c8[0x33] = '\0';
  acStack_c8[0x34] = '\0';
  acStack_c8[0x35] = '\0';
  acStack_c8[0x36] = '\0';
  acStack_c8[0x37] = '\0';
  acStack_c8[0x38] = '\0';
  acStack_c8[0x39] = '\0';
  acStack_c8[0x3a] = '\0';
  acStack_c8[0x3b] = '\0';
  acStack_c8[0x3c] = '\0';
  acStack_c8[0x3d] = '\0';
  acStack_c8[0x3e] = '\0';
  acStack_c8[0x3f] = 0;
  if (0xf < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  puStack_e8 = &UNK_1807cd240;
  plStack_e0 = param_3;
  _snprintf(acStack_c8,0x3f,&UNK_1807e55a8,param_2);
  acStack_c8[0x40] = '\0';
  acStack_c8[0x41] = '\0';
  acStack_c8[0x42] = '\0';
  acStack_c8[0x43] = '\0';
  acStack_c8[0x44] = '\0';
  acStack_c8[0x45] = '\0';
  acStack_c8[0x46] = '\0';
  acStack_c8[0x47] = '\0';
  acStack_c8[0x48] = '\0';
  acStack_c8[0x49] = '\0';
  acStack_c8[0x4a] = '\0';
  acStack_c8[0x4b] = '\0';
  acStack_c8[0x4c] = '\0';
  acStack_c8[0x4d] = '\0';
  acStack_c8[0x4e] = '\0';
  acStack_c8[0x4f] = '\0';
  acStack_c8[0x50] = '\0';
  acStack_c8[0x51] = '\0';
  acStack_c8[0x52] = '\0';
  acStack_c8[0x53] = '\0';
  acStack_c8[0x54] = '\0';
  acStack_c8[0x55] = '\0';
  acStack_c8[0x56] = '\0';
  acStack_c8[0x57] = '\0';
  acStack_c8[0x58] = '\0';
  acStack_c8[0x59] = '\0';
  acStack_c8[0x5a] = '\0';
  acStack_c8[0x5b] = '\0';
  acStack_c8[0x5c] = '\0';
  acStack_c8[0x5d] = '\0';
  acStack_c8[0x5e] = '\0';
  acStack_c8[0x5f] = '\0';
  acStack_c8[0x60] = '\0';
  acStack_c8[0x61] = '\0';
  acStack_c8[0x62] = '\0';
  acStack_c8[99] = '\0';
  acStack_c8[100] = '\0';
  acStack_c8[0x65] = '\0';
  acStack_c8[0x66] = '\0';
  acStack_c8[0x67] = '\0';
  acStack_c8[0x68] = '\0';
  acStack_c8[0x69] = '\0';
  acStack_c8[0x6a] = '\0';
  acStack_c8[0x6b] = '\0';
  acStack_c8[0x6c] = '\0';
  acStack_c8[0x6d] = '\0';
  acStack_c8[0x6e] = '\0';
  acStack_c8[0x6f] = '\0';
  acStack_c8[0x70] = '\0';
  acStack_c8[0x71] = '\0';
  acStack_c8[0x72] = '\0';
  acStack_c8[0x73] = '\0';
  acStack_c8[0x74] = '\0';
  acStack_c8[0x75] = '\0';
  acStack_c8[0x76] = '\0';
  acStack_c8[0x77] = '\0';
  acStack_c8[0x78] = '\0';
  acStack_c8[0x79] = '\0';
  acStack_c8[0x7a] = '\0';
  acStack_c8[0x7b] = '\0';
  acStack_c8[0x7c] = '\0';
  acStack_c8[0x7d] = '\0';
  acStack_c8[0x7e] = '\0';
  acStack_c8[0x7f] = 0;
  if (0xf < (ulonglong)param_4[3]) {
    param_4 = (longlong *)*param_4;
  }
  puStack_e8 = &UNK_1807cd240;
  plStack_e0 = param_4;
  _snprintf(acStack_c8 + 0x40,0x3f);
  lVar1 = param_1 + 0x178;
  lStack_d8 = lVar1;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  plVar8 = (longlong *)**(longlong **)(param_1 + 0x168);
  if (plVar8 != *(longlong **)(param_1 + 0x168)) {
    do {
      plVar10 = plVar8 + 2;
      if (acStack_c8[0] != '\0') {
        lVar5 = -1;
        do {
          lVar3 = lVar5 + 1;
          lVar5 = lVar5 + 1;
        } while (acStack_c8[lVar3] != '\0');
      }
      lVar5 = FUN_1805820d0(plVar10,acStack_c8);
      if (lVar5 == 0) {
        cVar4 = FUN_18057a5b0(2);
        if (cVar4 != '\0') {
          plVar9 = plVar10;
          if (0xf < (ulonglong)plVar8[5]) {
            plVar9 = (longlong *)*plVar10;
          }
          uVar6 = FUN_18057a310();
          puStack_e8 = (undefined *)CONCAT44(puStack_e8._4_4_,0x487);
          plStack_e0 = plVar9;
          FUN_18057a4b0(uVar6,2,&UNK_1807e5670,&UNK_1807e55b0);
        }
        lVar5 = -1;
        do {
          lVar3 = lVar5 + 1;
          lVar5 = lVar5 + 1;
        } while (acStack_c8[lVar3] != '\0');
        if (acStack_c8[0x40] == '\0') {
          puStack_e8 = (undefined *)0x0;
        }
        else {
          puVar7 = (undefined *)0xffffffffffffffff;
          do {
            puStack_e8 = puVar7 + 1;
            pcVar2 = puVar7 + (longlong)(acStack_c8 + 0x41);
            puVar7 = puStack_e8;
          } while (*pcVar2 != '\0');
        }
        FUN_180583b60(plVar10,0);
        cVar4 = FUN_18057a5b0(2);
        if (cVar4 != '\0') {
          if (0xf < (ulonglong)plVar8[5]) {
            plVar10 = (longlong *)*plVar10;
          }
          uVar6 = FUN_18057a310();
          puStack_e8 = (undefined *)CONCAT44(puStack_e8._4_4_,0x489);
          plStack_e0 = plVar10;
          FUN_18057a4b0(uVar6,2);
        }
      }
      plVar8 = (longlong *)*plVar8;
    } while (plVar8 != (longlong *)*(longlong *)(param_1 + 0x168));
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_108);
  return;
}

