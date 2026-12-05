
short * FUN_18064c130(short *param_1,short *param_2,longlong *param_3)

{
  char cVar1;
  bool bVar2;
  short *psVar3;
  short *psVar4;
  int iVar5;
  uint uVar6;
  undefined *puStackX_10;
  undefined *apuStack_40 [3];
  undefined *apuStack_28 [4];
  
  psVar4 = param_1 + 1;
  iVar5 = 1;
  psVar3 = param_1 + (int)(uint)(psVar4 != param_2);
  uVar6 = (uint)(psVar4 != param_2);
  do {
    cVar1 = (char)*psVar3;
    if (cVar1 == '<') {
code_r0x00018064c1a4:
      if (0 < (int)uVar6) {
        if (*param_1 == 0x7b) {
          puStackX_10 = &UNK_1807ca1d0;
          __0exception_std__QEAA_AEBQEBD_Z(apuStack_40,&puStackX_10,psVar4,uVar6,0xfffffffffffffffe)
          ;
          apuStack_40[0] = &UNK_1807c9090;
          __0exception_std__QEAA_AEBV01__Z(apuStack_28,apuStack_40);
          apuStack_28[0] = &UNK_1807c9090;
          func_0x0001807464e2(apuStack_28,&UNK_18084e0d0);
          __1exception_std__UEAA_XZ(apuStack_40);
          return param_1;
        }
        psVar4 = param_1 + 2;
        *(short *)(*param_3 + 4) = *param_1;
      }
      if (iVar5 == 4) {
        FUN_180585cd0(param_3);
      }
      *(int *)(*param_3 + 8) = iVar5;
      return psVar4;
    }
    if (cVar1 == '=') {
      iVar5 = 4;
      goto code_r0x00018064c1a4;
    }
    if (cVar1 == '>') {
      iVar5 = 2;
      goto code_r0x00018064c1a4;
    }
    if (cVar1 == '^') {
      iVar5 = 3;
      goto code_r0x00018064c1a4;
    }
    psVar3 = psVar3 + -1;
    bVar2 = (int)uVar6 < 1;
    uVar6 = uVar6 - 1;
    if (bVar2) {
      return param_1;
    }
  } while( true );
}

