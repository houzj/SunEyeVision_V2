
undefined8 FUN_180655ee0(longlong param_1,undefined8 param_2,longlong *param_3)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  char cVar5;
  longlong lVar6;
  longlong *plVar7;
  undefined4 in_XMM0_Da;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  
  lVar1 = param_1 + 0x178;
  if (lVar1 != 0) {
    in_XMM0_Da = EnterCriticalSection(lVar1);
  }
  puVar2 = *(undefined8 **)(param_1 + 0x168);
  puVar3 = (undefined8 *)*puVar2;
  do {
    if (puVar3 == puVar2) {
code_r0x000180656051:
      if (lVar1 != 0) {
        LeaveCriticalSection(lVar1);
      }
      return 0;
    }
    plVar7 = puVar3 + 2;
    cVar5 = FUN_180655b90(in_XMM0_Da,plVar7,param_2);
    in_XMM0_Da = extraout_XMM0_Da;
    if (cVar5 != '\0') {
      lVar4 = *param_3;
      lVar6 = FUN_1805a2d50(param_3,lVar4,*(undefined8 *)(lVar4 + 8),plVar7);
      if (param_3[1] == 0x555555555555554) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        goto code_r0x000180656051;
      }
      param_3[1] = param_3[1] + 1;
      *(longlong *)(lVar4 + 8) = lVar6;
      **(longlong **)(lVar6 + 8) = lVar6;
      cVar5 = FUN_18057a5b0(1);
      in_XMM0_Da = extraout_XMM0_Da_00;
      if (cVar5 != '\0') {
        if (0xf < (ulonglong)puVar3[5]) {
          plVar7 = (longlong *)*plVar7;
        }
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          uRam0000000180879368 = 0;
          uRam0000000180879370 = 0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        in_XMM0_Da = FUN_18057a4b0(0x180879360,1,&UNK_1807e50c8,&UNK_1807e50a0,0x2b9,plVar7);
      }
    }
    puVar3 = (undefined8 *)*puVar3;
  } while( true );
}

