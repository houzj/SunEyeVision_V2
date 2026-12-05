
ulonglong FUN_18063b3c0(uint *param_1,longlong *param_2)

{
  undefined1 *puVar1;
  undefined8 uVar2;
  ushort uVar3;
  longlong lVar4;
  undefined1 *puVar5;
  ulonglong uVar6;
  byte bVar7;
  uint uVar8;
  ushort *puVar9;
  ulonglong uVar10;
  ushort *puVar11;
  int iStackX_8;
  
  uVar3 = *(ushort *)((longlong)param_1 + 0xe);
  switch(uVar3 & 7) {
  case 0:
    FUN_18063baa0(param_2);
    uVar6 = FUN_18063b8d0(param_2);
    break;
  case 1:
    FUN_18063baa0(param_2);
    lVar4 = *param_2;
    if (*(longlong *)(lVar4 + 0x20) - *(longlong *)(lVar4 + 0x18) < 5) {
      FUN_1805fbdb0(lVar4,5);
    }
    puVar1 = *(undefined1 **)(*param_2 + 0x18);
    *(undefined1 **)(*param_2 + 0x18) = puVar1 + 1;
    *puVar1 = 0x66;
    puVar1 = *(undefined1 **)(*param_2 + 0x18);
    *(undefined1 **)(*param_2 + 0x18) = puVar1 + 1;
    *puVar1 = 0x61;
    puVar1 = *(undefined1 **)(*param_2 + 0x18);
    *(undefined1 **)(*param_2 + 0x18) = puVar1 + 1;
    *puVar1 = 0x6c;
    puVar1 = *(undefined1 **)(*param_2 + 0x18);
    *(undefined1 **)(*param_2 + 0x18) = puVar1 + 1;
    *puVar1 = 0x73;
    puVar5 = *(undefined1 **)(*param_2 + 0x18);
    puVar1 = puVar5 + 1;
    *(undefined1 **)(*param_2 + 0x18) = puVar1;
    *puVar5 = 0x65;
    uVar6 = CONCAT71((int7)((ulonglong)puVar1 >> 8),1);
    break;
  case 2:
    FUN_18063baa0(param_2);
    lVar4 = *param_2;
    if (*(longlong *)(lVar4 + 0x20) - *(longlong *)(lVar4 + 0x18) < 4) {
      FUN_1805fbdb0(lVar4,4);
    }
    puVar1 = *(undefined1 **)(*param_2 + 0x18);
    *(undefined1 **)(*param_2 + 0x18) = puVar1 + 1;
    *puVar1 = 0x74;
    puVar1 = *(undefined1 **)(*param_2 + 0x18);
    *(undefined1 **)(*param_2 + 0x18) = puVar1 + 1;
    *puVar1 = 0x72;
    puVar1 = *(undefined1 **)(*param_2 + 0x18);
    *(undefined1 **)(*param_2 + 0x18) = puVar1 + 1;
    *puVar1 = 0x75;
    puVar5 = *(undefined1 **)(*param_2 + 0x18);
    puVar1 = puVar5 + 1;
    *(undefined1 **)(*param_2 + 0x18) = puVar1;
    *puVar5 = 0x65;
    uVar6 = CONCAT71((int7)((ulonglong)puVar1 >> 8),1);
    break;
  case 3:
    uVar6 = FUN_18063b7d0(param_2);
    if ((char)uVar6 != '\0') {
      uVar6 = *(ulonglong *)(param_1 + 2) & 0xffffffffffff;
      if (uVar6 != (ulonglong)*param_1 * 0x20 + uVar6) {
        puVar9 = (ushort *)(uVar6 + 0xe);
        do {
          if ((*puVar9 & 0x1000) == 0) {
            iStackX_8 = *(int *)(puVar9 + -7);
            puVar11 = (ushort *)(*(ulonglong *)(puVar9 + -3) & 0xffffffffffff);
          }
          else {
            iStackX_8 = 0xd - *(char *)((longlong)puVar9 + -1);
            puVar11 = puVar9 + -7;
          }
          FUN_18063baa0(param_2);
          uVar6 = FUN_18063b950(param_2,puVar11,iStackX_8);
          if (((char)uVar6 == '\0') ||
             (uVar6 = FUN_18063b3c0(puVar9 + 1,param_2), (char)uVar6 == '\0'))
          goto code_r0x00018063b519;
          puVar11 = puVar9 + 9;
          puVar9 = puVar9 + 0x10;
        } while (puVar11 !=
                 (ushort *)
                 ((ulonglong)*param_1 * 0x20 + (*(ulonglong *)(param_1 + 2) & 0xffffffffffff)));
      }
      param_2[4] = param_2[4] + -0x10;
      lVar4 = *param_2;
      if (*(longlong *)(lVar4 + 0x20) - *(longlong *)(lVar4 + 0x18) < 1) {
        FUN_1805fbdb0(lVar4,1);
      }
      puVar5 = *(undefined1 **)(lVar4 + 0x18);
      puVar1 = puVar5 + 1;
      *(undefined1 **)(lVar4 + 0x18) = puVar1;
      *puVar5 = 0x7d;
      return CONCAT71((int7)((ulonglong)puVar1 >> 8),1);
    }
    goto code_r0x00018063b519;
  case 4:
    uVar6 = FUN_18063b850(param_2);
    if ((char)uVar6 != '\0') {
      uVar10 = *(ulonglong *)(param_1 + 2) & 0xffffffffffff;
      if (uVar10 != (ulonglong)*param_1 * 0x10 + uVar10) {
        do {
          uVar6 = FUN_18063b3c0(uVar10,param_2);
          if ((char)uVar6 == '\0') goto code_r0x00018063b519;
          uVar10 = uVar10 + 0x10;
        } while (uVar10 != (ulonglong)*param_1 * 0x10 +
                           (*(ulonglong *)(param_1 + 2) & 0xffffffffffff));
      }
      param_2[4] = param_2[4] + -0x10;
      lVar4 = *param_2;
      if (*(longlong *)(lVar4 + 0x20) - *(longlong *)(lVar4 + 0x18) < 1) {
        FUN_1805fbdb0(lVar4,1);
      }
      puVar5 = *(undefined1 **)(lVar4 + 0x18);
      puVar1 = puVar5 + 1;
      *(undefined1 **)(lVar4 + 0x18) = puVar1;
      *puVar5 = 0x5d;
      return CONCAT71((int7)((ulonglong)puVar1 >> 8),1);
    }
code_r0x00018063b519:
    uVar6 = uVar6 & 0xffffffffffffff00;
    break;
  case 5:
    if ((uVar3 & 0x1000) == 0) {
      uVar8 = *param_1;
      param_1 = (uint *)(*(ulonglong *)(param_1 + 2) & 0xffffffffffff);
    }
    else {
      uVar8 = 0xd - (int)*(char *)((longlong)param_1 + 0xd);
    }
    FUN_18063baa0(param_2);
    uVar6 = FUN_18063b950(param_2,param_1,uVar8);
    break;
  default:
    if ((uVar3 >> 9 & 1) == 0) {
      bVar7 = (byte)uVar3;
      if ((bVar7 >> 5 & 1) == 0) {
        if ((bVar7 >> 6 & 1) == 0) {
          uVar2 = *(undefined8 *)param_1;
          if ((char)bVar7 < '\0') {
            FUN_18063baa0(param_2);
            uVar6 = FUN_18063b140(param_2,uVar2);
          }
          else {
            FUN_18063baa0(param_2);
            uVar6 = FUN_18063b1d0(param_2,uVar2);
          }
        }
        else {
          uVar8 = *param_1;
          FUN_18063baa0(param_2);
          uVar6 = FUN_18063b0c0(param_2,uVar8);
        }
      }
      else {
        uVar8 = *param_1;
        FUN_18063baa0(param_2);
        uVar6 = FUN_18063b030(param_2,uVar8);
      }
    }
    else {
      uVar2 = *(undefined8 *)param_1;
      FUN_18063baa0(param_2);
      uVar6 = FUN_18063b250(param_2,(int)uVar2);
    }
  }
  return uVar6;
}

