
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

char * FUN_1806af160(longlong param_1,char *param_2,undefined4 *param_3,int param_4)

{
  int iVar1;
  int iVar2;
  char *pcVar3;
  longlong *plVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong lVar7;
  undefined4 uStack_48;
  undefined4 uStack_44;
  char *pcStack_40;
  undefined4 uStack_38;
  
  *(undefined1 *)(param_1 + 0x50) = 0;
  *(undefined4 *)(param_1 + 0x54) = 0;
  FUN_1806aba90(param_1 + 0x58,&UNK_1807c90ad);
  *(undefined8 *)(param_1 + 100) = 0;
  lVar6 = _UNK_1807c8670;
  if ((param_2 == (char *)0x0) || (*param_2 == '\0')) {
    if (*(char *)(param_1 + 0x50) != '\0') {
      return (char *)0x0;
    }
    *(undefined1 *)(param_1 + 0x50) = 1;
    *(undefined4 *)(param_1 + 0x54) = 0xc;
    lVar7 = -1;
    do {
      lVar7 = lVar7 + 1;
    } while (*(char *)(lVar6 + lVar7) != '\0');
  }
  else {
    *(undefined8 *)(param_1 + 8) = 0xffffffffffffffff;
    if (param_3 == (undefined4 *)0x0) {
      *(undefined8 *)(param_1 + 8) = 0;
    }
    else {
      *(undefined4 *)(param_1 + 8) = *param_3;
      *(undefined4 *)(param_1 + 0xc) = param_3[1];
    }
    uStack_38 = *(undefined4 *)(param_1 + 0x60);
    uStack_48 = *(undefined4 *)(param_1 + 8);
    uStack_44 = *(undefined4 *)(param_1 + 0xc);
    *(undefined8 *)(param_1 + 8) = *(undefined8 *)(param_1 + 8);
    if ((((param_4 == 0) && (*param_2 == -0x11)) && (param_2[1] == -0x45)) && (param_2[2] == -0x41))
    {
      param_4 = 1;
      *(undefined1 *)(param_1 + 0x6c) = 1;
    }
    pcStack_40 = param_2;
    pcVar3 = (char *)FUN_1806ae940(param_2,param_4);
    lVar6 = _UNK_1807c8670;
    if (pcVar3 == (char *)0x0) {
      if (*(char *)(param_1 + 0x50) != '\0') {
        return (char *)0x0;
      }
      *(undefined1 *)(param_1 + 0x50) = 1;
      *(undefined4 *)(param_1 + 0x54) = 0xc;
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (*(char *)(lVar6 + lVar7) != '\0');
    }
    else {
      do {
        if ((*pcVar3 == '\0') ||
           (plVar4 = (longlong *)FUN_1806af4a0(param_1,pcVar3), plVar4 == (longlong *)0x0)) break;
        uVar5 = (**(code **)(*plVar4 + 0x10))(plVar4,pcVar3,&uStack_48,param_4);
        FUN_1806ac560(param_1,plVar4);
        if ((param_4 == 0) && (lVar6 = (**(code **)(*plVar4 + 0x68))(plVar4), lVar6 != 0)) {
          lVar6 = (**(code **)(*plVar4 + 0x68))(plVar4);
          lVar6 = *(longlong *)(lVar6 + 0x58);
          if (*(char *)(lVar6 + 0x10) != '\0') {
            pcVar3 = "UTF-8";
            do {
              if (*pcVar3 == '\0') goto code_r0x0001806af35a;
              iVar1 = tolower((int)pcVar3[lVar6 + -0x1807d2348]);
              iVar2 = tolower((int)*pcVar3);
            } while ((iVar1 == iVar2) && (pcVar3 = pcVar3 + 1, pcVar3[lVar6 + -0x1807d2348] != '\0')
                    );
            if (*pcVar3 != '\0') {
              pcVar3 = "UTF8";
              if (*(char *)(lVar6 + 0x10) != '\0') {
                do {
                  if (*pcVar3 == '\0') goto code_r0x0001806af35a;
                  iVar1 = tolower((int)pcVar3[lVar6 + -0x1807eccc8]);
                  iVar2 = tolower((int)*pcVar3);
                } while ((iVar1 == iVar2) &&
                        (pcVar3 = pcVar3 + 1, pcVar3[lVar6 + -0x1807eccc8] != '\0'));
                if (*pcVar3 == '\0') goto code_r0x0001806af35a;
              }
              param_4 = 2;
              goto code_r0x0001806af35f;
            }
          }
code_r0x0001806af35a:
          param_4 = 1;
        }
code_r0x0001806af35f:
        pcVar3 = (char *)FUN_1806ae940(uVar5,param_4);
      } while (pcVar3 != (char *)0x0);
      lVar6 = _UNK_1807c8670;
      if (*(longlong *)(param_1 + 0x28) != 0) {
        return pcVar3;
      }
      if (*(char *)(param_1 + 0x50) != '\0') {
        return (char *)0x0;
      }
      *(undefined1 *)(param_1 + 0x50) = 1;
      *(undefined4 *)(param_1 + 0x54) = 0xc;
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (*(char *)(lVar6 + lVar7) != '\0');
    }
  }
  FUN_1806aba90(param_1 + 0x58);
  *(undefined8 *)(param_1 + 100) = 0xffffffffffffffff;
  return (char *)0x0;
}

