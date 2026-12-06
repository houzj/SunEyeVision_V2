
/* WARNING: Removing unreachable block (ram,0x0001800180c7) */
/* WARNING: Removing unreachable block (ram,0x00018001812a) */

char * FUN_180017ef0(char *param_1,char *param_2,longlong *param_3)

{
  char cVar1;
  undefined4 uVar2;
  char *pcVar3;
  char *local_res8;
  char *local_98;
  longlong *local_90;
  char *local_88;
  undefined **local_80 [3];
  undefined **local_68 [3];
  undefined8 local_50;
  undefined **local_48 [3];
  undefined **local_30 [3];
  
  local_50 = 0xfffffffffffffffe;
  if (*param_1 == '}') {
    return param_1;
  }
  pcVar3 = (char *)FUN_1800163e0();
  if (pcVar3 == param_2) {
    return pcVar3;
  }
  cVar1 = *pcVar3;
  if (cVar1 == ' ') {
    FUN_180016510(param_3);
    *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 1;
LAB_180017f74:
    pcVar3 = pcVar3 + 1;
  }
  else {
    if (cVar1 == '+') {
      FUN_180016510(param_3);
      *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 3;
      goto LAB_180017f74;
    }
    if (cVar1 == '-') {
      FUN_180016510(param_3);
      *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 4;
      goto LAB_180017f74;
    }
  }
  if (pcVar3 != param_2) {
    if (*pcVar3 == '#') {
      FUN_1800165b0(param_3);
      *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 8;
      pcVar3 = pcVar3 + 1;
      if (pcVar3 == param_2) {
        return pcVar3;
      }
    }
    if (*pcVar3 == '0') {
      FUN_1800165b0(param_3);
      *(undefined4 *)(*param_3 + 8) = 4;
      *(undefined2 *)(*param_3 + 4) = 0x30;
      pcVar3 = pcVar3 + 1;
      if (pcVar3 == param_2) {
        return pcVar3;
      }
    }
    pcVar3 = (char *)FUN_180016fb0(pcVar3,param_2,param_3);
    if (pcVar3 != param_2) {
      if (*pcVar3 == '.') {
        local_res8 = pcVar3 + 1;
        if (local_res8 == param_2) {
LAB_1800180d7:
          local_98 = "missing precision specifier";
          std::exception::exception((exception *)local_80,&local_98);
          local_80[0] = fmt::v5::format_error::vftable;
          std::exception::exception((exception *)local_30,(exception *)local_80);
          local_30[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
          _CxxThrowException(local_30,(ThrowInfo *)&DAT_1802a03a0);
        }
        if ((int)*local_res8 - 0x30U < 10) {
          uVar2 = FUN_180015e80(&local_res8,param_2);
          *(undefined4 *)(*param_3 + 0xc) = uVar2;
        }
        else {
          if (*local_res8 != 0x7b) goto LAB_1800180d7;
          local_res8 = pcVar3 + 2;
          if (((local_res8 == param_2) ||
              (local_90 = param_3, local_res8 = (char *)FUN_180017be0(local_res8,param_2,&local_90),
              local_res8 == param_2)) ||
             (cVar1 = *local_res8, local_res8 = local_res8 + 1, cVar1 != '}')) {
            local_88 = "invalid format string";
            std::exception::exception((exception *)local_68,&local_88);
            local_68[0] = fmt::v5::format_error::vftable;
            std::exception::exception((exception *)local_48,(exception *)local_68);
            local_48[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
            _CxxThrowException(local_48,(ThrowInfo *)&DAT_1802a03a0);
          }
        }
        pcVar3 = local_res8;
        FUN_180017e60(param_3);
      }
      if ((pcVar3 != param_2) && (cVar1 = *pcVar3, cVar1 != '}')) {
        pcVar3 = pcVar3 + 1;
        *(char *)(*param_3 + 0x11) = cVar1;
      }
    }
  }
  return pcVar3;
}

