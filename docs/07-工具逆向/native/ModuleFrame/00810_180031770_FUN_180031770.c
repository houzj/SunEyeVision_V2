
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180031770(basic_streambuf<char,std::char_traits<char>_> *param_1)

{
  ulonglong uVar1;
  byte *pbVar2;
  code *pcVar3;
  uint uVar4;
  int iVar5;
  ulonglong uVar6;
  char *pcVar7;
  longlong lVar8;
  char *pcVar9;
  undefined1 auStackY_a8 [32];
  byte local_68;
  char local_67 [7];
  char *local_60;
  byte *local_58;
  undefined8 local_50;
  char local_48;
  undefined7 uStack_47;
  ulonglong local_38;
  ulonglong local_30;
  ulonglong local_28;
  
  local_50 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStackY_a8;
  uVar6 = **(ulonglong **)(param_1 + 0x38);
  if (uVar6 != 0) {
    iVar5 = **(int **)(param_1 + 0x50);
    if (uVar6 < uVar6 + (longlong)iVar5) {
      **(int **)(param_1 + 0x50) = iVar5 + -1;
      pbVar2 = (byte *)**(longlong **)(param_1 + 0x38);
      **(longlong **)(param_1 + 0x38) = (longlong)(pbVar2 + 1);
      return (ulonglong)*pbVar2;
    }
  }
  if (*(longlong *)(param_1 + 0x90) == 0) {
    uVar6 = 0xffffffffffffffff;
  }
  else {
    if ((basic_streambuf<char,std::char_traits<char>_> *)**(longlong **)(param_1 + 0x18) ==
        param_1 + 0x80) {
      std::basic_streambuf<char,std::char_traits<char>_>::setg
                (param_1,*(char **)(param_1 + 0x68),*(char **)(param_1 + 0x68),
                 *(char **)(param_1 + 0x70));
    }
    if (*(longlong *)(param_1 + 0x78) == 0) {
      uVar4 = fgetc(*(FILE **)(param_1 + 0x90));
      if (uVar4 == 0xffffffff) {
        uVar6 = 0xffffffffffffffff;
      }
      else {
        uVar6 = (ulonglong)(uVar4 & 0xff);
      }
    }
    else {
      local_30 = 0xf;
      local_38 = 0;
      local_48 = '\0';
      iVar5 = fgetc(*(FILE **)(param_1 + 0x90));
      uVar6 = 0xffffffffffffffff;
LAB_180031868:
      if (iVar5 == -1) goto LAB_180031a2b;
      if (-local_38 - 1 < 2) {
        std::_Xlength_error("string too long");
        goto LAB_180031a2b;
      }
      uVar1 = local_38 + 1;
      if (uVar1 == 0xffffffffffffffff) {
        std::_Xlength_error("string too long");
        pcVar3 = (code *)swi(3);
        uVar6 = (*pcVar3)();
        return uVar6;
      }
      if (local_30 < uVar1) {
        FUN_180006770(&local_48,uVar1,local_38);
LAB_1800318c8:
        if (uVar1 != 0) goto LAB_1800318d5;
      }
      else {
        if (uVar1 == 0) {
          local_38 = 0;
          pcVar7 = &local_48;
          if (0xf < local_30) {
            pcVar7 = (char *)CONCAT71(uStack_47,local_48);
          }
          *pcVar7 = '\0';
          goto LAB_1800318c8;
        }
LAB_1800318d5:
        pcVar7 = &local_48;
        if (0xf < local_30) {
          pcVar7 = (char *)CONCAT71(uStack_47,local_48);
        }
        pcVar7[local_38] = (char)iVar5;
        pcVar7 = &local_48;
        if (0xf < local_30) {
          pcVar7 = (char *)CONCAT71(uStack_47,local_48);
        }
        local_38 = uVar1;
        pcVar7[uVar1] = '\0';
      }
      pcVar7 = &local_48;
      if (0xf < local_30) {
        pcVar7 = (char *)CONCAT71(uStack_47,local_48);
      }
      pcVar9 = &local_48;
      if (0xf < local_30) {
        pcVar9 = (char *)CONCAT71(uStack_47,local_48);
      }
      iVar5 = std::codecvt<char,char,int>::in
                        (*(codecvt<char,char,int> **)(param_1 + 0x78),(int *)(param_1 + 0x84),pcVar9
                         ,pcVar7 + local_38,&local_60,(char *)&local_68,local_67,(char **)&local_58)
      ;
      if (iVar5 < 0) goto LAB_180031a2b;
      if (1 < iVar5) {
        if (iVar5 != 3) goto LAB_180031a2b;
        if (local_38 != 0) {
          pcVar7 = &local_48;
          if (0xf < local_30) {
            pcVar7 = (char *)CONCAT71(uStack_47,local_48);
          }
          memcpy_s(&local_68,1,pcVar7,1);
          goto LAB_1800319ce;
        }
LAB_18003199c:
        iVar5 = fgetc(*(FILE **)(param_1 + 0x90));
        goto LAB_180031868;
      }
      if (local_58 == &local_68) {
        pcVar7 = &local_48;
        if (0xf < local_30) {
          pcVar7 = (char *)CONCAT71(uStack_47,local_48);
        }
        FUN_1800066a0(&local_48,0,(longlong)local_60 - (longlong)pcVar7);
        goto LAB_18003199c;
      }
      pcVar7 = &local_48;
      if (0xf < local_30) {
        pcVar7 = (char *)CONCAT71(uStack_47,local_48);
      }
      iVar5 = ((int)local_38 - (int)local_60) + (int)pcVar7;
      lVar8 = (longlong)iVar5;
      if (0 < iVar5) {
        do {
          lVar8 = lVar8 + -1;
          ungetc((int)local_60[lVar8],*(FILE **)(param_1 + 0x90));
        } while (0 < lVar8);
      }
LAB_1800319ce:
      uVar6 = (ulonglong)local_68;
LAB_180031a2b:
      if (0xf < local_30) {
        operator_delete((void *)CONCAT71(uStack_47,local_48));
      }
    }
    uVar6 = uVar6 & 0xffffffff;
  }
  return uVar6;
}

