
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

char * FUN_1806b07a0(longlong *param_1,undefined8 param_2,longlong *param_3,int param_4)

{
  char cVar1;
  longlong *plVar2;
  bool bVar3;
  int iVar4;
  char *pcVar5;
  longlong lVar6;
  char *pcVar7;
  int iVar8;
  longlong lVar9;
  undefined *puStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  longlong lStack_58;
  longlong lStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  
  pcVar5 = (char *)FUN_1806ae940(param_2,param_4);
  for (plVar2 = param_1; plVar2 != (longlong *)0x0; plVar2 = (longlong *)plVar2[3]) {
    lVar6 = (**(code **)(*plVar2 + 0x20))(plVar2);
    if (lVar6 != 0) {
      lVar6 = (**(code **)(*plVar2 + 0x20))(plVar2);
      goto code_r0x0001806b0810;
    }
  }
  lVar6 = 0;
code_r0x0001806b0810:
  if ((pcVar5 != (char *)0x0) && (*pcVar5 != '\0')) {
    pcVar7 = "<?xml";
    do {
      if (*pcVar7 == '\0') goto code_r0x0001806b0880;
      iVar8 = (int)(pcVar5 + -0x1807ecce0)[(longlong)pcVar7];
      if ((param_4 != 1) || (iVar8 < 0x80)) {
        iVar8 = tolower(iVar8);
      }
      iVar4 = (int)*pcVar7;
      if ((param_4 != 1) || (iVar4 < 0x80)) {
        iVar4 = tolower(iVar4);
      }
    } while ((iVar8 == iVar4) &&
            (pcVar7 = pcVar7 + 1, (pcVar5 + -0x1807ecce0)[(longlong)pcVar7] != '\0'));
    if (*pcVar7 == '\0') {
code_r0x0001806b0880:
      if (param_3 != (longlong *)0x0) {
        FUN_1806ae7f0(param_3,pcVar5,param_4);
        param_1[1] = *param_3;
      }
      FUN_1806aba90(param_1 + 10,&UNK_1807c90ad,0);
      FUN_1806aba90(param_1 + 0xb,&UNK_1807c90ad,0);
      FUN_1806aba90(param_1 + 0xc,&UNK_1807c90ad,0);
      pcVar5 = pcVar5 + 5;
joined_r0x0001806b08f0:
      do {
        if (pcVar5 == (char *)0x0) {
          return (char *)0x0;
        }
        if (*pcVar5 == '\0') {
          return (char *)0x0;
        }
        if (*pcVar5 == '>') {
          return pcVar5 + 1;
        }
        pcVar5 = (char *)FUN_1806ae940(pcVar5,param_4);
        pcVar7 = "version";
        if ((pcVar5 == (char *)0x0) || (*pcVar5 == '\0')) {
code_r0x0001806b0990:
          bVar3 = false;
        }
        else {
          do {
            if (*pcVar7 == '\0') goto code_r0x0001806b0988;
            iVar8 = (int)(pcVar5 + -0x1807ecd30)[(longlong)pcVar7];
            if ((param_4 != 1) || (iVar8 < 0x80)) {
              iVar8 = tolower(iVar8);
            }
            iVar4 = (int)*pcVar7;
            if ((param_4 != 1) || (iVar4 < 0x80)) {
              iVar4 = tolower(iVar4);
            }
          } while ((iVar8 == iVar4) &&
                  (pcVar7 = pcVar7 + 1, (pcVar5 + -0x1807ecd30)[(longlong)pcVar7] != '\0'));
          if (*pcVar7 != '\0') goto code_r0x0001806b0990;
code_r0x0001806b0988:
          bVar3 = true;
        }
        if (bVar3) {
          uStack_70 = 0xffffffffffffffff;
          uStack_68 = 0;
          puStack_78 = &UNK_1807ec7e0;
          lStack_58 = 0x180879250;
          lStack_50 = 0x180879250;
          uStack_60 = 0;
          uStack_40 = 0;
          uStack_48 = 0;
          pcVar5 = (char *)FUN_1806b02d0(&puStack_78,pcVar5,param_3,param_4);
          lVar6 = lStack_50;
          lVar9 = -1;
          do {
            lVar9 = lVar9 + 1;
          } while (*(char *)(lStack_50 + 0x10 + lVar9) != '\0');
          FUN_1806aba90(param_1 + 10);
          if (lVar6 != 0x180879250) {
            ___V_YAXPEAX_Z(lVar6);
          }
          if (lStack_58 != 0x180879250) {
            ___V_YAXPEAX_Z();
          }
          goto joined_r0x0001806b08f0;
        }
        pcVar7 = "encoding";
        if ((pcVar5 == (char *)0x0) || (*pcVar5 == '\0')) {
code_r0x0001806b0a94:
          bVar3 = false;
        }
        else {
          do {
            if (*pcVar7 == '\0') goto code_r0x0001806b0a90;
            iVar8 = (int)pcVar7[(longlong)(pcVar5 + -0x1807ecd10)];
            if ((param_4 != 1) || (iVar8 < 0x80)) {
              iVar8 = tolower(iVar8);
            }
            iVar4 = (int)*pcVar7;
            if ((param_4 != 1) || (iVar4 < 0x80)) {
              iVar4 = tolower(iVar4);
            }
          } while ((iVar8 == iVar4) &&
                  (pcVar7 = pcVar7 + 1, pcVar7[(longlong)(pcVar5 + -0x1807ecd10)] != '\0'));
          if (*pcVar7 != '\0') goto code_r0x0001806b0a94;
code_r0x0001806b0a90:
          bVar3 = true;
        }
        if (bVar3) {
          uStack_70 = 0xffffffffffffffff;
          uStack_68 = 0;
          puStack_78 = &UNK_1807ec7e0;
          lStack_58 = 0x180879250;
          lStack_50 = 0x180879250;
          uStack_60 = 0;
          uStack_40 = 0;
          uStack_48 = 0;
          pcVar5 = (char *)FUN_1806b02d0(&puStack_78,pcVar5,param_3,param_4);
          lVar6 = lStack_50;
          lVar9 = -1;
          do {
            lVar9 = lVar9 + 1;
          } while (*(char *)(lStack_50 + 0x10 + lVar9) != '\0');
          FUN_1806aba90(param_1 + 0xb);
code_r0x0001806b0b06:
          if (lVar6 != 0x180879250) {
            ___V_YAXPEAX_Z(lVar6);
          }
          if (lStack_58 != 0x180879250) {
            ___V_YAXPEAX_Z();
          }
        }
        else {
          pcVar7 = "standalone";
          if ((pcVar5 == (char *)0x0) || (*pcVar5 == '\0')) {
code_r0x0001806b0b97:
            bVar3 = false;
          }
          else {
            do {
              if (*pcVar7 == '\0') goto code_r0x0001806b0b93;
              iVar8 = (int)pcVar7[(longlong)(pcVar5 + -0x1807ecd20)];
              if ((param_4 != 1) || (iVar8 < 0x80)) {
                iVar8 = tolower(iVar8);
              }
              iVar4 = (int)*pcVar7;
              if ((param_4 != 1) || (iVar4 < 0x80)) {
                iVar4 = tolower(iVar4);
              }
            } while ((iVar8 == iVar4) &&
                    (pcVar7 = pcVar7 + 1, pcVar7[(longlong)(pcVar5 + -0x1807ecd20)] != '\0'));
            if (*pcVar7 != '\0') goto code_r0x0001806b0b97;
code_r0x0001806b0b93:
            bVar3 = true;
          }
          if (bVar3) {
            uStack_70 = 0xffffffffffffffff;
            uStack_68 = 0;
            puStack_78 = &UNK_1807ec7e0;
            lStack_58 = 0x180879250;
            lStack_50 = 0x180879250;
            uStack_60 = 0;
            uStack_40 = 0;
            uStack_48 = 0;
            pcVar5 = (char *)FUN_1806b02d0(&puStack_78,pcVar5,param_3,param_4);
            lVar6 = lStack_50;
            lVar9 = -1;
            do {
              lVar9 = lVar9 + 1;
            } while (*(char *)(lStack_50 + 0x10 + lVar9) != '\0');
            FUN_1806aba90(param_1 + 0xc);
            goto code_r0x0001806b0b06;
          }
          while( true ) {
            if (pcVar5 == (char *)0x0) {
              return (char *)0x0;
            }
            cVar1 = *pcVar5;
            if ((((cVar1 == '\0') || (cVar1 == '>')) || (iVar8 = isspace(cVar1), iVar8 != 0)) ||
               ((cVar1 == '\n' || (cVar1 == '\r')))) break;
            pcVar5 = pcVar5 + 1;
          }
        }
      } while( true );
    }
  }
  if ((lVar6 != 0) && (*(char *)(lVar6 + 0x50) == '\0')) {
    *(undefined1 *)(lVar6 + 0x50) = 1;
    *(undefined4 *)(lVar6 + 0x54) = 0xb;
    lVar9 = -1;
    do {
      lVar9 = lVar9 + 1;
    } while (*(char *)(_UNK_1807c8668 + lVar9) != '\0');
    FUN_1806aba90(lVar6 + 0x58);
    *(undefined8 *)(lVar6 + 100) = 0xffffffffffffffff;
  }
  return (char *)0x0;
}

