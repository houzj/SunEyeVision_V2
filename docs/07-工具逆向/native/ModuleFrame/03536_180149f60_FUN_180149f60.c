
/* WARNING: Removing unreachable block (ram,0x00018014a043) */

short * FUN_180149f60(short *param_1,short *param_2,longlong *param_3)

{
  char cVar1;
  bool bVar2;
  short *psVar3;
  short *psVar4;
  int iVar5;
  uint uVar6;
  char *local_res10;
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  psVar4 = param_1 + 1;
  iVar5 = 1;
  psVar3 = param_1 + (int)(uint)(psVar4 != param_2);
  uVar6 = (uint)(psVar4 != param_2);
  do {
    cVar1 = (char)*psVar3;
    if (cVar1 == '<') {
LAB_180149fd4:
      if (0 < (int)uVar6) {
        if (*param_1 == 0x7b) {
          local_res10 = "invalid fill character \'{\'";
          std::exception::exception((exception *)local_40,&local_res10);
          local_40[0] = fmt::v5::format_error::vftable;
          std::exception::exception((exception *)local_28,(exception *)local_40);
          local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
          _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
        }
        psVar4 = param_1 + 2;
        *(short *)(*param_3 + 4) = *param_1;
      }
      if (iVar5 == 4) {
        FUN_1800165b0(param_3);
      }
      *(int *)(*param_3 + 8) = iVar5;
      return psVar4;
    }
    if (cVar1 == '=') {
      iVar5 = 4;
      goto LAB_180149fd4;
    }
    if (cVar1 == '>') {
      iVar5 = 2;
      goto LAB_180149fd4;
    }
    if (cVar1 == '^') {
      iVar5 = 3;
      goto LAB_180149fd4;
    }
    psVar3 = psVar3 + -1;
    bVar2 = (int)uVar6 < 1;
    uVar6 = uVar6 - 1;
    if (bVar2) {
      return param_1;
    }
  } while( true );
}

