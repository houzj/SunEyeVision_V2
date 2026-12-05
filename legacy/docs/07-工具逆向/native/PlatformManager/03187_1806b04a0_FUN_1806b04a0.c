
char * FUN_1806b04a0(longlong *param_1,char *param_2,longlong *param_3,undefined4 param_4)

{
  longlong *plVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  longlong lVar5;
  undefined1 auVar6 [16];
  longlong lVar7;
  char *pcVar8;
  undefined8 uVar9;
  longlong *plVar10;
  char *pcVar11;
  longlong lStackX_8;
  
  plVar1 = param_1 + 7;
  FUN_1806aba90(plVar1,&UNK_1807c90ad,0);
  for (plVar10 = param_1; plVar10 != (longlong *)0x0; plVar10 = (longlong *)plVar10[3]) {
    lVar7 = (**(code **)(*plVar10 + 0x20))(plVar10);
    if (lVar7 != 0) {
      lVar7 = (**(code **)(*plVar10 + 0x20))(plVar10);
      goto code_r0x0001806b0519;
    }
  }
  lVar7 = 0;
code_r0x0001806b0519:
  if (param_3 != (longlong *)0x0) {
    FUN_1806ae7f0(param_3,param_2,param_4);
    param_1[1] = *param_3;
  }
  pcVar8 = "<![CDATA[";
  if ((char)param_1[10] == '\0') {
    pcVar11 = "<![CDATA[";
    if ((param_2 != (char *)0x0) && (*param_2 != '\0')) {
      do {
        if (*pcVar11 == '\0') goto code_r0x0001806b05a3;
      } while (((param_2 + -0x1807ecac8)[(longlong)pcVar11] == *pcVar11) &&
              (pcVar11 = pcVar11 + 1, (param_2 + -0x1807ecac8)[(longlong)pcVar11] != '\0'));
      if (*pcVar11 == '\0') goto code_r0x0001806b05a3;
    }
    pcVar8 = (char *)FUN_1806aedb0(param_2,plVar1,1,&UNK_1807ecadc);
    if ((pcVar8 != (char *)0x0) && (*pcVar8 != '\0')) {
      return pcVar8 + -1;
    }
  }
  else {
code_r0x0001806b05a3:
    *(undefined1 *)(param_1 + 10) = 1;
    if ((param_2 != (char *)0x0) && (*param_2 != '\0')) {
      do {
        if (*pcVar8 == '\0') goto code_r0x0001806b05de;
      } while (((param_2 + -0x1807ecac8)[(longlong)pcVar8] == *pcVar8) &&
              (pcVar8 = pcVar8 + 1, (param_2 + -0x1807ecac8)[(longlong)pcVar8] != '\0'));
      if (*pcVar8 == '\0') {
code_r0x0001806b05de:
        pcVar8 = param_2 + 9;
        if (pcVar8 != (char *)0x0) {
          param_2 = param_2 + -0x1807ecaaf;
          while( true ) {
            pcVar11 = "]]>";
            if (*pcVar8 == '\0') break;
            do {
              if (*pcVar11 == '\0') goto code_r0x0001806b0729;
            } while ((param_2[(longlong)pcVar11] == *pcVar11) &&
                    (pcVar11 = pcVar11 + 1, param_2[(longlong)pcVar11] != '\0'));
            if (*pcVar11 == '\0') break;
            lStackX_8 = CONCAT71(lStackX_8._1_7_,*pcVar8);
            lVar7 = *(longlong *)*plVar1;
            uVar2 = lVar7 + 1;
            uVar4 = ((longlong *)*plVar1)[1];
            if ((uVar4 < uVar2) && (uVar3 = uVar4 + uVar2, uVar4 < uVar3)) {
              if (uVar3 == 0) {
                plVar10 = (longlong *)0x180879250;
              }
              else {
                auVar6._8_8_ = 0;
                auVar6._0_8_ = uVar3 + 0x1b >> 2;
                uVar9 = SUB168(ZEXT816(4) * auVar6,0);
                if (SUB168(ZEXT816(4) * auVar6,8) != 0) {
                  uVar9 = 0xffffffffffffffff;
                }
                plVar10 = (longlong *)func_0x000180745af4(uVar9);
                *plVar10 = lVar7;
                *(undefined1 *)(lVar7 + 0x10 + (longlong)plVar10) = 0;
                plVar10[1] = uVar3;
              }
              func_0x000180746604(plVar10 + 2,(undefined8 *)*plVar1 + 2,*(undefined8 *)*plVar1);
              lVar5 = *plVar1;
              *plVar1 = (longlong)plVar10;
              if (lVar5 != 0x180879250) {
                ___V_YAXPEAX_Z();
              }
            }
            memmove(*plVar1 + *(longlong *)*plVar1 + 0x10,&lStackX_8,1);
            *(ulonglong *)*plVar1 = uVar2;
            *(undefined1 *)(lVar7 + 0x11 + *plVar1) = 0;
            param_2 = param_2 + 1;
            pcVar8 = pcVar8 + 1;
            if (pcVar8 == (char *)0x0) break;
          }
        }
code_r0x0001806b0729:
        lStackX_8 = 0x180879250;
        pcVar8 = (char *)FUN_1806aedb0(pcVar8,&lStackX_8,0,&UNK_1807ecab8);
        if (lStackX_8 == 0x180879250) {
          return pcVar8;
        }
        ___V_YAXPEAX_Z();
        return pcVar8;
      }
    }
    if (lVar7 != 0) {
      FUN_1806af410(lVar7,0xe,param_2,param_3,param_4);
    }
  }
  return (char *)0x0;
}

