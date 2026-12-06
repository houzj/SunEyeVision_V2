
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180638dd0(undefined8 param_1,longlong param_2,ulonglong param_3,ulonglong *param_4)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  undefined1 auStack_88 [32];
  undefined1 *puStack_68;
  undefined *puStack_60;
  undefined8 uStack_58;
  undefined1 auStack_50 [8];
  undefined1 uStack_48;
  undefined7 uStack_47;
  longlong lStack_38;
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if (param_2 == 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_60 = &UNK_1807e3248;
      puStack_68 = (undefined1 *)CONCAT44(puStack_68._4_4_,0x1f1a);
      FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807e3828);
    }
    goto code_r0x000180638f81;
  }
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    puStack_68 = (undefined1 *)CONCAT44(puStack_68._4_4_,0x1f1b);
    FUN_18057a4b0(uVar4,2,&UNK_1807e3800,&UNK_1807e3828);
  }
  uStack_30 = 0xf;
  lStack_38 = 0;
  uStack_48 = 0;
  auStack_50[0] = 0;
  FUN_180577de0(&uStack_48,&UNK_1807c90ad,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar3 = FUN_1805fae80(0x180879580,auStack_50);
  lVar1 = param_3 - 1;
  if (iVar3 == 0) {
    if (lStack_38 + 8U <= param_3) {
      puStack_68 = &uStack_48;
      if (0xf < uStack_30) {
        puStack_68 = (undefined1 *)CONCAT71(uStack_47,uStack_48);
      }
      _snprintf(param_2,lVar1,&UNK_1807e3668,auStack_50[0]);
      goto code_r0x000180638f5c;
    }
    *param_4 = lStack_38 + 8U;
    _snprintf(param_2,lVar1,&UNK_1807d7c04,0xe0000012);
  }
  else {
    _snprintf(param_2,lVar1,&UNK_1807d7c04,iVar3);
code_r0x000180638f5c:
    uVar5 = 0xffffffffffffffff;
    do {
      uVar5 = uVar5 + 1;
    } while (*(char *)(param_2 + uVar5) != '\0');
    *param_4 = uVar5;
  }
  if (0xf < uStack_30) {
    __3_YAXPEAX_Z(CONCAT71(uStack_47,uStack_48));
  }
code_r0x000180638f81:
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_88);
  return;
}

