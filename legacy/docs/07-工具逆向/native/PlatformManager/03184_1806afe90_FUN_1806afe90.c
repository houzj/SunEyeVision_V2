
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

char * FUN_1806afe90(longlong *param_1,undefined8 param_2,longlong *param_3,undefined4 param_4)

{
  longlong *plVar1;
  ulonglong uVar2;
  char *pcVar3;
  longlong lVar4;
  longlong lVar5;
  char *pcVar6;
  ulonglong uVar7;
  longlong lVar8;
  char acStackX_8 [8];
  
  for (plVar1 = param_1; plVar1 != (longlong *)0x0; plVar1 = (longlong *)plVar1[3]) {
    lVar5 = (**(code **)(*plVar1 + 0x20))(plVar1);
    if (lVar5 != 0) {
      lVar5 = (**(code **)(*plVar1 + 0x20))(plVar1);
      goto code_r0x0001806afedd;
    }
  }
  lVar5 = 0;
code_r0x0001806afedd:
  pcVar6 = (char *)FUN_1806ae940(param_2,param_4);
  if (param_3 != (longlong *)0x0) {
    FUN_1806ae7f0(param_3,pcVar6,param_4);
    param_1[1] = *param_3;
  }
  lVar4 = _UNK_1807c8658;
  if ((pcVar6 == (char *)0x0) || (*pcVar6 != '<')) {
    if ((lVar5 != 0) && (*(char *)(lVar5 + 0x50) == '\0')) {
      *(undefined1 *)(lVar5 + 0x50) = 1;
      *(undefined4 *)(lVar5 + 0x54) = 9;
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (*(char *)(lVar4 + lVar8) != '\0');
      FUN_1806aba90(lVar5 + 0x58);
      *(undefined8 *)(lVar5 + 100) = 0xffffffffffffffff;
      if ((pcVar6 != (char *)0x0) && (param_3 != (longlong *)0x0)) {
        FUN_1806ae7f0(param_3,pcVar6,param_4);
        *(longlong *)(lVar5 + 100) = *param_3;
      }
    }
  }
  else {
    FUN_1806aba90(param_1 + 7,&UNK_1807c90ad);
    lVar4 = _UNK_1807c8658;
    while (pcVar3 = pcVar6 + 1, _UNK_1807c8658 = lVar4, pcVar3 != (char *)0x0) {
      acStackX_8[0] = *pcVar3;
      if (acStackX_8[0] == '\0') {
        if (*pcVar3 != '>') {
          return pcVar3;
        }
code_r0x0001806affe5:
        return pcVar6 + 2;
      }
      if (acStackX_8[0] == '>') goto code_r0x0001806affe5;
      uVar2 = ((longlong *)param_1[7])[1];
      uVar7 = *(longlong *)param_1[7] + 1;
      if (uVar2 < uVar7) {
        FUN_1806ab9e0(param_1 + 7,uVar2 + uVar7);
      }
      memmove(param_1[7] + *(longlong *)param_1[7] + 0x10,acStackX_8);
      *(ulonglong *)param_1[7] = uVar7;
      *(undefined1 *)(param_1[7] + 0x10 + uVar7) = 0;
      lVar4 = _UNK_1807c8658;
      pcVar6 = pcVar3;
    }
    if ((lVar5 != 0) && (*(char *)(lVar5 + 0x50) == '\0')) {
      *(undefined1 *)(lVar5 + 0x50) = 1;
      *(undefined4 *)(lVar5 + 0x54) = 9;
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (*(char *)(lVar4 + lVar8) != '\0');
      FUN_1806aba90(lVar5 + 0x58);
      *(undefined8 *)(lVar5 + 100) = 0xffffffffffffffff;
    }
  }
  return (char *)0x0;
}

