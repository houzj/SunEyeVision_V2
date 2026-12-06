
ulonglong FUN_180576640(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  int iVar2;
  uint uVar3;
  byte *pbVar4;
  ulonglong uVar5;
  char *pcVar6;
  ulonglong uVar7;
  int iVar8;
  
code_r0x000180576655:
  do {
    pbVar4 = (byte *)*param_2;
    uVar5 = 0;
    if (pbVar4 < (byte *)param_2[1]) {
      bVar1 = *pbVar4;
      uVar5 = (ulonglong)bVar1;
      if ((char)bVar1 < '\x01') goto code_r0x000180576673;
      pbVar4 = pbVar4 + 1;
      *(uint *)(param_2 + 4) = (uint)bVar1;
      *param_2 = pbVar4;
code_r0x000180576692:
      iVar8 = (int)uVar5;
      iVar2 = (int)(uVar5 >> 3);
      if (iVar2 == 1) {
        if (iVar8 == 8) {
          pbVar4 = (byte *)*param_2;
          uVar5 = 0;
          if ((pbVar4 < (byte *)param_2[1]) && (uVar5 = (ulonglong)*pbVar4, *pbVar4 < 0x80)) {
            *param_2 = pbVar4 + 1;
          }
          else {
            uVar5 = FUN_1806f7de0(param_2,uVar5);
            if ((longlong)uVar5 < 0) goto code_r0x0001805767c8;
          }
          *(uint *)(param_1 + 0x28) = (uint)(uVar5 >> 1) & 0x7fffffff ^ -((uint)uVar5 & 1);
          *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
          pcVar6 = (char *)*param_2;
          if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == '\x10')) goto code_r0x000180576726;
          goto code_r0x000180576655;
        }
      }
      else if (iVar2 == 2) {
        if (iVar8 == 0x10) goto code_r0x00018057672c;
        if (iVar8 == 0x12) {
          uVar5 = FUN_180578e50(param_2);
          while( true ) {
            if ((char)uVar5 == '\0') goto code_r0x0001805767c8;
            pcVar6 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar6) || (*pcVar6 != '\x10')) break;
code_r0x000180576726:
            *param_2 = pcVar6 + 1;
code_r0x00018057672c:
            uVar5 = FUN_180578980();
          }
          pbVar4 = (byte *)param_2[1];
          if (((byte *)*param_2 == pbVar4) &&
             ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
              (pbVar4 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
              *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
            *(undefined4 *)(param_2 + 4) = 0;
            *(undefined1 *)((longlong)param_2 + 0x24) = 1;
            goto code_r0x00018057677d;
          }
          goto code_r0x000180576655;
        }
      }
    }
    else {
code_r0x000180576673:
      uVar3 = FUN_1806f7cc0(param_2,uVar5);
      uVar5 = (ulonglong)uVar3;
      *(uint *)(param_2 + 4) = uVar3;
      uVar3 = uVar3 - 1;
      pbVar4 = (byte *)(ulonglong)CONCAT31((int3)(uVar3 >> 8),uVar3 < 0x7f);
      if (uVar3 < 0x7f) goto code_r0x000180576692;
    }
    if (((int)uVar5 == 0) || (pbVar4 = (byte *)(uVar5 & 0xffffffffffffff07), (char)pbVar4 == '\x04')
       ) {
code_r0x00018057677d:
      return CONCAT71((int7)((ulonglong)pbVar4 >> 8),1);
    }
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar7 = FUN_180571530();
    }
    else {
      uVar7 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    uVar5 = FUN_1806f41f0(param_2,uVar5,uVar7);
    if ((char)uVar5 == '\0') {
code_r0x0001805767c8:
      return uVar5 & 0xffffffffffffff00;
    }
  } while( true );
}

