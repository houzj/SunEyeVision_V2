
ulonglong FUN_180573520(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  char *pcVar2;
  int iVar3;
  uint uVar4;
  byte *pbVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  int iVar8;
  
  do {
    do {
      do {
        while( true ) {
          pbVar5 = (byte *)*param_2;
          uVar7 = 0;
          if (pbVar5 < (byte *)param_2[1]) break;
code_r0x000180573553:
          uVar4 = FUN_1806f7cc0(param_2,uVar7);
          uVar7 = (ulonglong)uVar4;
          *(uint *)(param_2 + 4) = uVar4;
          uVar4 = uVar4 - 1;
          pbVar5 = (byte *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
          if (uVar4 < 0x7f) goto code_r0x00018057356e;
code_r0x000180573589:
          if (((int)uVar7 == 0) ||
             (pbVar5 = (byte *)(uVar7 & 0xffffffffffffff07), (char)pbVar5 == '\x04'))
          goto code_r0x0001805736c4;
          if ((*(byte *)(param_1 + 8) & 1) == 0) {
            uVar6 = FUN_180571530();
          }
          else {
            uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
          }
          uVar7 = FUN_1806f41f0(param_2,uVar7,uVar6);
          if ((char)uVar7 == '\0') {
code_r0x0001805736f0:
            return uVar7 & 0xffffffffffffff00;
          }
        }
        bVar1 = *pbVar5;
        uVar7 = (ulonglong)bVar1;
        if ((char)bVar1 < '\x01') goto code_r0x000180573553;
        pbVar5 = pbVar5 + 1;
        *(uint *)(param_2 + 4) = (uint)bVar1;
        *param_2 = pbVar5;
code_r0x00018057356e:
        iVar8 = (int)uVar7;
        iVar3 = (int)(uVar7 >> 3);
        if (iVar3 != 1) {
          if (iVar3 == 2) {
            if (iVar8 == 0x10) goto code_r0x000180573623;
          }
          else if ((iVar3 == 10) && (iVar8 == 0x52)) goto code_r0x000180573683;
          goto code_r0x000180573589;
        }
        if (iVar8 != 8) goto code_r0x000180573589;
        pbVar5 = (byte *)*param_2;
        uVar7 = 0;
        if ((pbVar5 < (byte *)param_2[1]) && (uVar7 = (ulonglong)*pbVar5, *pbVar5 < 0x80)) {
          *param_2 = pbVar5 + 1;
        }
        else {
          uVar7 = FUN_1806f7de0(param_2,uVar7);
          if ((longlong)uVar7 < 0) goto code_r0x0001805736f0;
        }
        *(uint *)(param_1 + 0x18) = (uint)(uVar7 >> 1) & 0x7fffffff ^ -((uint)uVar7 & 1);
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
        pcVar2 = (char *)*param_2;
      } while (((char *)param_2[1] <= pcVar2) || (*pcVar2 != '\x10'));
      *param_2 = pcVar2 + 1;
code_r0x000180573623:
      pbVar5 = (byte *)*param_2;
      uVar7 = 0;
      if ((pbVar5 < (byte *)param_2[1]) && (uVar7 = (ulonglong)*pbVar5, *pbVar5 < 0x80)) {
        *param_2 = pbVar5 + 1;
      }
      else {
        uVar7 = FUN_1806f7de0(param_2,uVar7);
        if ((longlong)uVar7 < 0) goto code_r0x0001805736f0;
      }
      *(uint *)(param_1 + 0x1c) = (uint)(uVar7 >> 1) & 0x7fffffff ^ -((uint)uVar7 & 1);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      pcVar2 = (char *)*param_2;
    } while (((char *)param_2[1] <= pcVar2) || (*pcVar2 != 'R'));
    *param_2 = pcVar2 + 1;
code_r0x000180573683:
    FUN_1805716a0(param_1);
    uVar7 = FUN_1805787e0(param_2);
    if ((char)uVar7 == '\0') goto code_r0x0001805736f0;
    pbVar5 = (byte *)param_2[1];
  } while (((byte *)*param_2 != pbVar5) ||
          ((*(int *)((longlong)param_2 + 0x2c) == 0 &&
           (pbVar5 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
           *(uint *)(param_2 + 3) != *(uint *)(param_2 + 5)))));
  *(undefined4 *)(param_2 + 4) = 0;
  *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x0001805736c4:
  return CONCAT71((int7)((ulonglong)pbVar5 >> 8),1);
}

