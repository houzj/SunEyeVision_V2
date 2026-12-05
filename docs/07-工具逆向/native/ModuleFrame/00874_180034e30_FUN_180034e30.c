
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180034eaf) */

ulonglong FUN_180034e30(longlong *param_1)

{
  code *pcVar1;
  int iVar2;
  ulonglong uVar3;
  size_t sVar4;
  char ****ppppcVar5;
  size_t _Count;
  undefined1 auStackY_88 [32];
  char *local_58;
  undefined8 local_50;
  char ***local_48;
  undefined1 local_40;
  ulonglong local_38;
  ulonglong local_30;
  ulonglong local_28;
  
  local_50 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStackY_88;
  if ((param_1[0xf] == 0) || (*(char *)((longlong)param_1 + 0x81) == '\0')) {
    uVar3 = CONCAT71((int7)(local_28 >> 8),1);
  }
  else {
    uVar3 = (**(code **)(*param_1 + 0x18))(param_1,0xffffffff);
    if ((int)uVar3 == -1) {
      uVar3 = uVar3 & 0xffffffffffffff00;
    }
    else {
      local_30 = 0xf;
      local_48 = (char ***)0x0;
      local_38 = 8;
      local_40 = 0;
LAB_180034ec0:
      ppppcVar5 = &local_48;
      if (0xf < local_30) {
        ppppcVar5 = (char ****)local_48;
      }
      iVar2 = std::codecvt<char,char,int>::unshift
                        ((codecvt<char,char,int> *)param_1[0xf],(int *)((longlong)param_1 + 0x84),
                         (char *)ppppcVar5,(char *)((longlong)ppppcVar5 + local_38),&local_58);
      if (iVar2 == 0) {
        *(undefined1 *)((longlong)param_1 + 0x81) = 0;
LAB_180034f0c:
        ppppcVar5 = &local_48;
        if (0xf < local_30) {
          ppppcVar5 = (char ****)local_48;
        }
        _Count = (longlong)local_58 - (longlong)ppppcVar5;
        if (_Count != 0) {
          ppppcVar5 = &local_48;
          if (0xf < local_30) {
            ppppcVar5 = (char ****)local_48;
          }
          sVar4 = fwrite(ppppcVar5,1,_Count,(FILE *)param_1[0x12]);
          if (_Count != sVar4) goto LAB_180035004;
        }
        if (*(char *)((longlong)param_1 + 0x81) == '\0') goto LAB_180035024;
        if (_Count == 0) {
          if (-local_38 - 1 < 9) {
            std::_Xlength_error("string too long");
            pcVar1 = (code *)swi(3);
            uVar3 = (*pcVar1)();
            return uVar3;
          }
          uVar3 = local_38 + 8;
          if (uVar3 == 0xffffffffffffffff) {
            std::_Xlength_error("string too long");
            pcVar1 = (code *)swi(3);
            uVar3 = (*pcVar1)();
            return uVar3;
          }
          if (local_30 < uVar3) {
            FUN_180006770(&local_48,uVar3);
            if (uVar3 == 0) goto LAB_180034ec0;
          }
          else if (uVar3 == 0) {
            local_38 = 0;
            ppppcVar5 = &local_48;
            if (0xf < local_30) {
              ppppcVar5 = (char ****)local_48;
            }
            *(undefined1 *)ppppcVar5 = 0;
            goto LAB_180034ec0;
          }
          ppppcVar5 = &local_48;
          if (0xf < local_30) {
            ppppcVar5 = (char ****)local_48;
          }
          *(undefined8 *)((longlong)ppppcVar5 + local_38) = 0;
          ppppcVar5 = &local_48;
          if (0xf < local_30) {
            ppppcVar5 = (char ****)local_48;
          }
          local_38 = uVar3;
          *(undefined1 *)((longlong)ppppcVar5 + uVar3) = 0;
        }
        goto LAB_180034ec0;
      }
      if (iVar2 == 1) goto LAB_180034f0c;
      if (iVar2 != 3) {
LAB_180035004:
        uVar3 = 0;
        goto LAB_180035026;
      }
LAB_180035024:
      uVar3 = 1;
LAB_180035026:
      if (0xf < local_30) {
        operator_delete(local_48);
      }
    }
  }
  return uVar3;
}

