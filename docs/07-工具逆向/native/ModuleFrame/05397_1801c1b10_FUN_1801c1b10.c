
ulonglong FUN_1801c1b10(longlong param_1,undefined8 *param_2)

{
  char *pcVar1;
  int iVar2;
  uint uVar3;
  byte *pbVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  byte bVar7;
  int iVar8;
  
LAB_1801c1b25:
  do {
    pbVar4 = (byte *)*param_2;
    uVar6 = 0;
    if ((byte *)param_2[1] <= pbVar4) {
LAB_1801c1b43:
      uVar3 = FUN_1801a6440(param_2,uVar6);
      uVar6 = (ulonglong)uVar3;
      *(uint *)(param_2 + 4) = uVar3;
      uVar3 = uVar3 - 1;
      pbVar4 = (byte *)(ulonglong)CONCAT31((int3)(uVar3 >> 8),uVar3 < 0x7f);
      if (uVar3 < 0x7f) goto LAB_1801c1b5e;
      goto LAB_1801c1b7c;
    }
    bVar7 = *pbVar4;
    uVar6 = (ulonglong)bVar7;
    if ((char)bVar7 < '\x01') goto LAB_1801c1b43;
    pbVar4 = pbVar4 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar7;
    *param_2 = pbVar4;
LAB_1801c1b5e:
    iVar8 = (int)uVar6;
    iVar2 = (int)(uVar6 >> 3);
    if (iVar2 == 1) {
      if (iVar8 == 10) {
        uVar6 = FUN_18000f160(param_2,param_1 + 0x18);
      }
      else {
        if (iVar8 != 8) goto LAB_1801c1b7c;
        uVar6 = FUN_18000e950(1,10,param_2,param_1 + 0x18);
      }
      if ((char)uVar6 == '\0') goto LAB_1801c1d38;
      pcVar1 = (char *)*param_2;
      if ((pcVar1 < (char *)param_2[1]) && (*pcVar1 == '\x12')) {
        *param_2 = pcVar1 + 1;
LAB_1801c1c0a:
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
        if (*(longlong *)(param_1 + 0x30) == DAT_1802b15e8) {
          FUN_180001ac0(param_1 + 0x30);
        }
        uVar6 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x30));
        if ((char)uVar6 == '\0') goto LAB_1801c1d38;
        pcVar1 = (char *)*param_2;
        if ((pcVar1 < (char *)param_2[1]) && (*pcVar1 == '\x18')) {
          *param_2 = pcVar1 + 1;
LAB_1801c1c54:
          pbVar4 = (byte *)*param_2;
          bVar7 = 0;
          if (pbVar4 < (byte *)param_2[1]) {
            bVar7 = *pbVar4;
            uVar6 = (ulonglong)bVar7;
            if (0x7f < bVar7) goto LAB_1801c1c72;
            *param_2 = pbVar4 + 1;
          }
          else {
LAB_1801c1c72:
            uVar6 = FUN_1801a6560(param_2,bVar7);
            if ((longlong)uVar6 < 0) goto LAB_1801c1d38;
          }
          *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
          *(int *)(param_1 + 0x38) = (int)uVar6;
          pcVar1 = (char *)*param_2;
          if ((pcVar1 < (char *)param_2[1]) && (*pcVar1 == ' ')) {
            *param_2 = pcVar1 + 1;
LAB_1801c1cab:
            pbVar4 = (byte *)*param_2;
            bVar7 = 0;
            if (pbVar4 < (byte *)param_2[1]) {
              bVar7 = *pbVar4;
              uVar3 = (uint)bVar7;
              if (0x7f < bVar7) goto LAB_1801c1cc9;
              *param_2 = pbVar4 + 1;
            }
            else {
LAB_1801c1cc9:
              uVar6 = FUN_1801a6560(param_2,bVar7);
              uVar3 = (uint)uVar6;
              if ((longlong)uVar6 < 0) goto LAB_1801c1d38;
            }
            *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
            *(uint *)(param_1 + 0x3c) = uVar3;
            pbVar4 = (byte *)param_2[1];
            if (((byte *)*param_2 == pbVar4) &&
               ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
                (pbVar4 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
                *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
              *(undefined4 *)(param_2 + 4) = 0;
              *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_1801c1d0c:
              return CONCAT71((int7)((ulonglong)pbVar4 >> 8),1);
            }
          }
        }
      }
      goto LAB_1801c1b25;
    }
    if (iVar2 == 2) {
      if (iVar8 != 0x12) goto LAB_1801c1b7c;
      goto LAB_1801c1c0a;
    }
    if (iVar2 == 3) {
      if (iVar8 != 0x18) goto LAB_1801c1b7c;
      goto LAB_1801c1c54;
    }
    if ((iVar2 == 4) && (iVar8 == 0x20)) goto LAB_1801c1cab;
LAB_1801c1b7c:
    if (((int)uVar6 == 0) || (pbVar4 = (byte *)(uVar6 & 0xffffffffffffff07), (char)pbVar4 == '\x04')
       ) goto LAB_1801c1d0c;
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar5 = FUN_180001be0();
    }
    else {
      uVar5 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    uVar6 = FUN_1801a2980(param_2,uVar6,uVar5);
    if ((char)uVar6 == '\0') {
LAB_1801c1d38:
      return uVar6 & 0xffffffffffffff00;
    }
  } while( true );
}

