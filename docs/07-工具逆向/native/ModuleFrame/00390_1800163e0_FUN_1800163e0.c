
/* WARNING: Removing unreachable block (ram,0x0001800164bf) */

char * FUN_1800163e0(char *param_1,char *param_2,longlong *param_3)

{
  char cVar1;
  bool bVar2;
  char *pcVar3;
  char *pcVar4;
  int iVar5;
  uint uVar6;
  char *local_res10;
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  pcVar4 = param_1 + 1;
  iVar5 = 1;
  pcVar3 = param_1 + (int)(uint)(pcVar4 != param_2);
  uVar6 = (uint)(pcVar4 != param_2);
  do {
    cVar1 = *pcVar3;
    if (cVar1 == '<') {
LAB_180016452:
      if (0 < (int)uVar6) {
        if (*param_1 == '{') {
          local_res10 = "invalid fill character \'{\'";
          std::exception::exception((exception *)local_40,&local_res10);
          local_40[0] = fmt::v5::format_error::vftable;
          std::exception::exception((exception *)local_28,(exception *)local_40);
          local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
          _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
        }
        pcVar4 = param_1 + 2;
        *(short *)(*param_3 + 4) = (short)*param_1;
      }
      if (iVar5 == 4) {
        FUN_1800165b0(param_3);
      }
      *(int *)(*param_3 + 8) = iVar5;
      return pcVar4;
    }
    if (cVar1 == '=') {
      iVar5 = 4;
      goto LAB_180016452;
    }
    if (cVar1 == '>') {
      iVar5 = 2;
      goto LAB_180016452;
    }
    if (cVar1 == '^') {
      iVar5 = 3;
      goto LAB_180016452;
    }
    pcVar3 = pcVar3 + -1;
    bVar2 = (int)uVar6 < 1;
    uVar6 = uVar6 - 1;
    if (bVar2) {
      return param_1;
    }
  } while( true );
}

