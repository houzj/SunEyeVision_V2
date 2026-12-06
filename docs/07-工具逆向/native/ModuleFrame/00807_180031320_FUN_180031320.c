
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180031429) */

ulonglong FUN_180031320(basic_streambuf<char,std::char_traits<char>_> *param_1,uint param_2)

{
  char *pcVar1;
  code *pcVar2;
  int iVar3;
  ulonglong uVar4;
  size_t sVar5;
  char ******ppppppcVar6;
  ulonglong uVar7;
  size_t _Count;
  ulonglong uVar8;
  char cVar9;
  undefined1 auStackY_b8 [32];
  char local_78;
  char local_77 [7];
  char *local_70;
  char *local_68;
  undefined8 local_60;
  char *****local_58;
  undefined1 local_50;
  ulonglong local_48;
  ulonglong local_40;
  ulonglong local_38;
  
  local_60 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStackY_b8;
  uVar7 = (ulonglong)param_2;
  if (param_2 == 0xffffffff) {
    uVar4 = 0;
  }
  else {
    uVar8 = **(ulonglong **)(param_1 + 0x40);
    cVar9 = (char)param_2;
    if (uVar8 != 0) {
      iVar3 = **(int **)(param_1 + 0x58);
      if (uVar8 < uVar8 + (longlong)iVar3) {
        **(int **)(param_1 + 0x58) = iVar3 + -1;
        pcVar1 = (char *)**(longlong **)(param_1 + 0x40);
        **(longlong **)(param_1 + 0x40) = (longlong)(pcVar1 + 1);
        *pcVar1 = cVar9;
        return uVar7;
      }
    }
    if (*(longlong *)(param_1 + 0x90) == 0) {
      uVar4 = 0xffffffffffffffff;
    }
    else {
      if ((basic_streambuf<char,std::char_traits<char>_> *)**(longlong **)(param_1 + 0x18) ==
          param_1 + 0x80) {
        std::basic_streambuf<char,std::char_traits<char>_>::setg
                  (param_1,*(char **)(param_1 + 0x68),*(char **)(param_1 + 0x68),
                   *(char **)(param_1 + 0x70));
      }
      if (*(longlong *)(param_1 + 0x78) == 0) {
        iVar3 = fputc((int)cVar9,*(FILE **)(param_1 + 0x90));
        uVar4 = 0xffffffff;
        if (iVar3 != -1) {
          uVar4 = uVar7;
        }
      }
      else {
        local_40 = 0xf;
        local_58 = (char *****)0x0;
        local_48 = 8;
        local_50 = 0;
        uVar8 = 0xffffffffffffffff;
        local_78 = cVar9;
LAB_180031440:
        ppppppcVar6 = &local_58;
        if (0xf < local_40) {
          ppppppcVar6 = (char ******)local_58;
        }
        iVar3 = std::codecvt<char,char,int>::out
                          (*(codecvt<char,char,int> **)(param_1 + 0x78),(int *)(param_1 + 0x84),
                           &local_78,local_77,&local_70,(char *)ppppppcVar6,
                           (char *)((longlong)ppppppcVar6 + local_48),&local_68);
        uVar4 = uVar8;
        if (iVar3 < 0) goto LAB_1800315e1;
        if (iVar3 < 2) {
          ppppppcVar6 = &local_58;
          if (0xf < local_40) {
            ppppppcVar6 = (char ******)local_58;
          }
          _Count = (longlong)local_68 - (longlong)ppppppcVar6;
          if (_Count != 0) {
            ppppppcVar6 = &local_58;
            if (0xf < local_40) {
              ppppppcVar6 = (char ******)local_58;
            }
            sVar5 = fwrite(ppppppcVar6,1,_Count,*(FILE **)(param_1 + 0x90));
            if (_Count != sVar5) goto LAB_1800315e1;
          }
          param_1[0x81] = (basic_streambuf<char,std::char_traits<char>_>)0x1;
          uVar4 = uVar7;
          if (local_70 != &local_78) goto LAB_1800315e1;
          if (_Count == 0) {
            uVar4 = uVar8;
            if (0x1f < local_48) goto LAB_1800315e1;
            if (-local_48 - 1 < 9) {
              std::_Xlength_error("string too long");
              pcVar2 = (code *)swi(3);
              uVar7 = (*pcVar2)();
              return uVar7;
            }
            uVar4 = local_48 + 8;
            if (uVar4 == 0xffffffffffffffff) {
              std::_Xlength_error("string too long");
              pcVar2 = (code *)swi(3);
              uVar7 = (*pcVar2)();
              return uVar7;
            }
            if (local_40 < uVar4) {
              FUN_180006770(&local_58,uVar4);
              if (uVar4 == 0) goto LAB_180031440;
            }
            else if (uVar4 == 0) {
              local_48 = 0;
              ppppppcVar6 = &local_58;
              if (0xf < local_40) {
                ppppppcVar6 = (char ******)local_58;
              }
              *(char *)ppppppcVar6 = '\0';
              goto LAB_180031440;
            }
            ppppppcVar6 = &local_58;
            if (0xf < local_40) {
              ppppppcVar6 = (char ******)local_58;
            }
            pcVar1 = (char *)((longlong)ppppppcVar6 + local_48);
            pcVar1[0] = '\0';
            pcVar1[1] = '\0';
            pcVar1[2] = '\0';
            pcVar1[3] = '\0';
            pcVar1[4] = '\0';
            pcVar1[5] = '\0';
            pcVar1[6] = '\0';
            pcVar1[7] = '\0';
            ppppppcVar6 = &local_58;
            if (0xf < local_40) {
              ppppppcVar6 = (char ******)local_58;
            }
            local_48 = uVar4;
            *(char *)((longlong)ppppppcVar6 + uVar4) = '\0';
          }
          goto LAB_180031440;
        }
        if (iVar3 == 3) {
          iVar3 = fputc((int)local_78,*(FILE **)(param_1 + 0x90));
          uVar4 = 0xffffffff;
          if (iVar3 != -1) {
            uVar4 = uVar7;
          }
        }
LAB_1800315e1:
        if (0xf < local_40) {
          operator_delete(local_58);
        }
      }
      uVar4 = uVar4 & 0xffffffff;
    }
  }
  return uVar4;
}

