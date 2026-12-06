
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805fa940(longlong param_1,longlong param_2,undefined8 param_3,int *param_4,
                  undefined8 *param_5)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  code *pcVar4;
  int *piVar5;
  longlong lVar6;
  undefined1 auStack_2f8 [32];
  undefined8 *puStack_2d8;
  int *piStack_2d0;
  undefined8 uStack_2c8;
  int aiStack_2b8 [2];
  undefined8 uStack_2b0;
  undefined8 uStack_2a8;
  undefined8 uStack_2a0;
  undefined8 uStack_298;
  int *piStack_290;
  undefined8 uStack_288;
  undefined8 uStack_280;
  undefined8 uStack_278;
  undefined8 uStack_270;
  undefined8 auStack_268 [3];
  ulonglong uStack_250;
  undefined1 uStack_248;
  undefined1 auStack_247 [511];
  ulonglong uStack_48;
  
  uStack_2a8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_2f8;
  if (param_2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      piStack_2d0 = (int *)&UNK_1807dc7e8;
      puStack_2d8 = (undefined8 *)CONCAT44(puStack_2d8._4_4_,0x283f);
      FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807dc7b0);
    }
    goto code_r0x0001805fac69;
  }
  if ((uRam00000001809767c4 & 1) == 0) {
    uRam00000001809767c4 = uRam00000001809767c4 | 1;
    FUN_1806a07f0();
    FUN_180745c88(&UNK_18075f4b0);
  }
  aiStack_2b8[0] = 0;
  piStack_2d0 = aiStack_2b8;
  puStack_2d8 = (undefined8 *)0x0;
  iVar2 = (**(code **)(lRam00000001809767d0 + 0x18))(0x1809767d0,1,2,6);
  if (iVar2 == 0) {
    if (0x31 < aiStack_2b8[0]) {
      uStack_248 = 0;
      func_0x000180746610(auStack_247,0,0x1ff);
      uStack_2b0 = 0x1ff;
      uStack_288 = 0;
      uStack_280 = 0;
      uStack_278 = 0;
      uStack_270 = 0;
      uStack_298 = 0;
      lVar6 = -1;
      do {
        lVar6 = lVar6 + 1;
      } while (*(char *)(param_2 + lVar6) != '\0');
      pcVar4 = *(code **)(param_1 + 0x7d518);
      uStack_2a0 = param_3;
      piStack_290 = param_4;
      if (pcVar4 == (code *)0x0) {
        if (*(longlong *)(param_1 + 0x7d510) != 0) {
          pcVar4 = (code *)GetProcAddress(*(longlong *)(param_1 + 0x7d510),&UNK_1807e3ba8);
        }
        *(code **)(param_1 + 0x7d518) = pcVar4;
        if (pcVar4 != (code *)0x0) goto code_r0x0001805fabb5;
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          piVar5 = (int *)FUN_18063bb80(auStack_268);
          if (0xf < *(ulonglong *)(piVar5 + 6)) {
            piVar5 = *(int **)piVar5;
          }
          uVar3 = FUN_18057a310();
          puStack_2d8 = (undefined8 *)CONCAT44(puStack_2d8._4_4_,99);
          piStack_2d0 = piVar5;
          FUN_18057a4b0(uVar3,4,&UNK_1807e3b88,&UNK_1807e3bc8);
          if (0xf < uStack_250) {
            __3_YAXPEAX_Z(auStack_268[0]);
          }
        }
        iVar2 = -0x1ffffff6;
code_r0x0001805fac24:
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar3 = FUN_18057a310();
          piStack_2d0 = (int *)CONCAT44(piStack_2d0._4_4_,iVar2);
          puStack_2d8 = (undefined8 *)CONCAT44(puStack_2d8._4_4_,0x2855);
          FUN_18057a4b0(uVar3,4,&UNK_1807dc8d0,&UNK_1807dc7b0);
        }
      }
      else {
code_r0x0001805fabb5:
        puStack_2d8 = &uStack_2a0;
        iVar2 = (*pcVar4)(param_2,lVar6,&uStack_248,&uStack_2b0);
        if (iVar2 == -0x1fffffee) {
          cVar1 = FUN_18057a5b0(3);
          if (cVar1 != '\0') {
            uVar3 = FUN_18057a310();
            uStack_2c8 = uStack_298;
            puStack_2d8 = (undefined8 *)CONCAT44(puStack_2d8._4_4_,0x2851);
            piStack_2d0 = param_4;
            FUN_18057a4b0(uVar3,3,&UNK_1807dbe88,&UNK_1807dc7b0);
          }
        }
        else if (iVar2 != 0) goto code_r0x0001805fac24;
      }
      *param_5 = uStack_298;
      goto code_r0x0001805fac69;
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      piStack_2d0 = (int *)CONCAT44(piStack_2d0._4_4_,iVar2);
      puStack_2d8 = (undefined8 *)CONCAT44(puStack_2d8._4_4_,0x243);
      FUN_18057a4b0(uVar3,4,&UNK_1807eb288,&UNK_1807eb2b8);
    }
  }
  cVar1 = FUN_18057a5b0(4);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    puStack_2d8 = (undefined8 *)CONCAT44(puStack_2d8._4_4_,0x2844);
    FUN_18057a4b0(uVar3,4,&UNK_1807dc8f0,&UNK_1807dc7b0);
  }
code_r0x0001805fac69:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_2f8);
  return;
}

