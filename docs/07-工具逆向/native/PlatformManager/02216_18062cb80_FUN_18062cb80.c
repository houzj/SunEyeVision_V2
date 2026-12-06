
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18062cb80(undefined8 param_1,longlong *param_2,undefined8 param_3)

{
  longlong lVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  int iVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined1 auStack_58 [32];
  undefined8 uStack_38;
  char acStack_30 [32];
  ulonglong uStack_10;
  longlong lVar7;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  puVar5 = (undefined8 *)(*param_2 + 0x20);
  if (0xf < *(ulonglong *)(*param_2 + 0x38)) {
    puVar5 = (undefined8 *)*puVar5;
  }
  uVar2 = atoi(puVar5);
  puVar5 = (undefined8 *)(*param_2 + 0x40);
  if (0xf < *(ulonglong *)(*param_2 + 0x58)) {
    puVar5 = (undefined8 *)*puVar5;
  }
  uVar3 = atoi(puVar5);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar4 = FUN_1805f0fb0(0x180879580,uVar2,uVar3,param_3);
  if (iVar4 != 0) {
    acStack_30[0] = '\0';
    acStack_30[1] = '\0';
    acStack_30[2] = '\0';
    acStack_30[3] = '\0';
    acStack_30[4] = '\0';
    acStack_30[5] = '\0';
    acStack_30[6] = '\0';
    acStack_30[7] = '\0';
    acStack_30[8] = '\0';
    acStack_30[9] = '\0';
    acStack_30[10] = '\0';
    acStack_30[0xb] = '\0';
    acStack_30[0xc] = '\0';
    acStack_30[0xd] = '\0';
    acStack_30[0xe] = '\0';
    acStack_30[0xf] = '\0';
    acStack_30[0x10] = '\0';
    acStack_30[0x11] = '\0';
    acStack_30[0x12] = '\0';
    acStack_30[0x13] = '\0';
    acStack_30[0x14] = '\0';
    acStack_30[0x15] = '\0';
    acStack_30[0x16] = '\0';
    acStack_30[0x17] = '\0';
    acStack_30[0x18] = '\0';
    acStack_30[0x19] = '\0';
    acStack_30[0x1a] = '\0';
    acStack_30[0x1b] = '\0';
    acStack_30[0x1c] = '\0';
    acStack_30[0x1d] = '\0';
    acStack_30[0x1e] = '\0';
    acStack_30[0x1f] = 0;
    _snprintf(acStack_30,0x1f,&UNK_1807d7c04,iVar4);
    if (acStack_30[0] == '\0') {
      lVar6 = 0;
    }
    else {
      lVar7 = -1;
      do {
        lVar6 = lVar7 + 1;
        lVar1 = lVar7 + 1;
        lVar7 = lVar6;
      } while (acStack_30[lVar1] != '\0');
    }
    FUN_180577de0(param_3,acStack_30,lVar6);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
  return;
}

