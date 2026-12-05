
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180150e13) */

undefined8 * FUN_180150d90(longlong param_1,undefined8 *param_2,wchar_t *param_3,wchar_t *param_4)

{
  ulonglong uVar1;
  char *pcVar2;
  code *pcVar3;
  wchar_t wVar4;
  int iVar5;
  undefined8 ******ppppppuVar6;
  char ******ppppppcVar7;
  undefined8 *puVar8;
  undefined1 auStackY_128 [32];
  wchar_t *local_e8;
  char *local_e0;
  char *****local_d8;
  undefined4 local_d0;
  undefined8 local_c8;
  undefined **local_c0 [3];
  undefined **local_a8 [3];
  undefined8 *****local_90 [2];
  ulonglong local_80;
  ulonglong local_78;
  char *****local_70;
  undefined1 local_68;
  ulonglong local_60;
  ulonglong local_58;
  ulonglong local_50;
  
  local_c8 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStackY_128;
  local_d0 = 0;
  local_58 = 0xf;
  local_78 = 0xf;
  local_80 = 0;
  local_90[0] = (undefined8 *****)((ulonglong)local_90[0] & 0xffffffffffffff00);
  if (*(char *)(param_1 + 0x5c) == '\0') {
    *(undefined4 *)(param_1 + 0x58) = DAT_1802b4600;
  }
  local_70 = (char *****)0x0;
  local_60 = 8;
  local_68 = 0;
  *(undefined8 *)(param_1 + 0x60) = 0;
  local_e8 = param_3;
  do {
    if (local_e8 == param_4) {
      param_2[3] = 0xf;
      param_2[2] = 0;
      *(undefined1 *)param_2 = 0;
      if (local_78 < 0x10) {
        if (local_80 + 1 != 0) {
          memmove(param_2,local_90,local_80 + 1);
        }
      }
      else {
        *param_2 = local_90[0];
        local_90[0] = (undefined8 ******)0x0;
      }
      param_2[2] = local_80;
      param_2[3] = local_78;
LAB_1801511a0:
      local_78 = 0xf;
      local_80 = 0;
      local_90[0] = (undefined8 *****)((ulonglong)local_90[0] & 0xffffffffffffff00);
      if (0xf < local_58) {
        operator_delete(local_70);
      }
      return param_2;
    }
    ppppppcVar7 = &local_70;
    if (0xf < local_58) {
      ppppppcVar7 = (char ******)local_70;
    }
    iVar5 = std::codecvt<wchar_t,char,int>::out
                      (*(codecvt<wchar_t,char,int> **)(param_1 + 8),(int *)(param_1 + 0x58),local_e8
                       ,param_4,&local_e8,(char *)ppppppcVar7,
                       (char *)((longlong)ppppppcVar7 + local_60),(char **)&local_d8);
    if (iVar5 < 0) {
LAB_1801510d3:
      if (*(char *)(param_1 + 0x5d) == '\0') {
        local_e0 = "bad conversion";
        std::exception::exception((exception *)local_c0,&local_e0);
        local_c0[0] = std::range_error::vftable;
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_c0,(ThrowInfo *)&DAT_1802a0420);
      }
      param_2[3] = 0xf;
      param_2[2] = 0;
      *(undefined1 *)param_2 = 0;
      FUN_180006470(param_2,param_1 + 0x18,0,0xffffffffffffffff);
      if (0xf < local_78) {
        operator_delete(local_90[0]);
      }
      goto LAB_1801511a0;
    }
    if (iVar5 < 2) {
      if (ppppppcVar7 < local_d8) {
        FUN_18001f5e0(local_90,ppppppcVar7,(longlong)local_d8 - (longlong)ppppppcVar7);
      }
      else {
        if (0xf < local_60) {
          if (*(char *)(param_1 + 0x5d) == '\0') {
            local_e0 = "bad conversion";
            std::exception::exception((exception *)local_a8,&local_e0);
            local_a8[0] = std::range_error::vftable;
                    /* WARNING: Subroutine does not return */
            _CxxThrowException(local_a8,(ThrowInfo *)&DAT_1802a0420);
          }
          param_2[3] = 0xf;
          param_2[2] = 0;
          *(undefined1 *)param_2 = 0;
          FUN_180006470(param_2,param_1 + 0x18,0,0xffffffffffffffff);
          if (0xf < local_78) {
            operator_delete(local_90[0]);
          }
          goto LAB_1801511a0;
        }
        if (-local_60 - 1 < 9) {
          std::_Xlength_error("string too long");
          pcVar3 = (code *)swi(3);
          puVar8 = (undefined8 *)(*pcVar3)();
          return puVar8;
        }
        uVar1 = local_60 + 8;
        if (uVar1 == 0xffffffffffffffff) {
          std::_Xlength_error("string too long");
          pcVar3 = (code *)swi(3);
          puVar8 = (undefined8 *)(*pcVar3)();
          return puVar8;
        }
        if (local_58 < uVar1) {
          FUN_180006770(&local_70);
LAB_180150fc3:
          if (uVar1 == 0) goto LAB_180150ffa;
        }
        else if (uVar1 == 0) {
          local_60 = 0;
          ppppppcVar7 = &local_70;
          if (0xf < local_58) {
            ppppppcVar7 = (char ******)local_70;
          }
          *(char *)ppppppcVar7 = '\0';
          goto LAB_180150fc3;
        }
        ppppppcVar7 = &local_70;
        if (0xf < local_58) {
          ppppppcVar7 = (char ******)local_70;
        }
        pcVar2 = (char *)((longlong)ppppppcVar7 + local_60);
        pcVar2[0] = '\0';
        pcVar2[1] = '\0';
        pcVar2[2] = '\0';
        pcVar2[3] = '\0';
        pcVar2[4] = '\0';
        pcVar2[5] = '\0';
        pcVar2[6] = '\0';
        pcVar2[7] = '\0';
        ppppppcVar7 = &local_70;
        if (0xf < local_58) {
          ppppppcVar7 = (char ******)local_70;
        }
        local_60 = uVar1;
        *(char *)((longlong)ppppppcVar7 + uVar1) = '\0';
      }
    }
    else {
      if (iVar5 != 3) goto LAB_1801510d3;
      for (; local_e8 != param_4; local_e8 = local_e8 + 1) {
        wVar4 = *local_e8;
        if (-local_80 - 1 < 2) {
          std::_Xlength_error("string too long");
          pcVar3 = (code *)swi(3);
          puVar8 = (undefined8 *)(*pcVar3)();
          return puVar8;
        }
        uVar1 = local_80 + 1;
        if (uVar1 == 0xffffffffffffffff) {
          std::_Xlength_error("string too long");
          pcVar3 = (code *)swi(3);
          puVar8 = (undefined8 *)(*pcVar3)();
          return puVar8;
        }
        if (local_78 < uVar1) {
          FUN_180006770(local_90,uVar1,local_80);
LAB_180150ef4:
          if (uVar1 != 0) goto LAB_180150f02;
        }
        else {
          if (uVar1 == 0) {
            ppppppuVar6 = local_90;
            if (0xf < local_78) {
              ppppppuVar6 = (undefined8 ******)local_90[0];
            }
            local_80 = uVar1;
            *(undefined1 *)ppppppuVar6 = 0;
            goto LAB_180150ef4;
          }
LAB_180150f02:
          ppppppuVar6 = local_90;
          if (0xf < local_78) {
            ppppppuVar6 = (undefined8 ******)local_90[0];
          }
          *(char *)(local_80 + (longlong)ppppppuVar6) = (char)wVar4;
          ppppppuVar6 = local_90;
          if (0xf < local_78) {
            ppppppuVar6 = (undefined8 ******)local_90[0];
          }
          local_80 = uVar1;
          *(undefined1 *)(uVar1 + (longlong)ppppppuVar6) = 0;
        }
      }
    }
LAB_180150ffa:
    *(longlong *)(param_1 + 0x60) = (longlong)local_e8 - (longlong)param_3 >> 1;
  } while( true );
}

