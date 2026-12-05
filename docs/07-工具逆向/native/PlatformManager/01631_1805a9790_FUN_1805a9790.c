
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805a9790(longlong param_1)

{
  char cVar1;
  int iVar2;
  ulonglong uVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  int iStack_40;
  undefined8 uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  iVar2 = *(int *)(param_1 + 0xfc);
  uVar3 = GetTickCount64();
  if ((ulonglong)(*(longlong *)(param_1 + 0x108) + (longlong)iVar2 * 60000) <= uVar3) {
    lVar4 = FUN_1805b76f0(*(undefined8 *)(param_1 + 0x20),auStack_30);
    lVar4 = *(longlong *)(lVar4 + 0x10);
    if (0xf < uStack_18) {
      __3_YAXPEAX_Z(auStack_30[0]);
    }
    if (((lVar4 != 0) && (*(char *)(param_1 + 0xfa) != '\0')) &&
       (*(char *)(param_1 + 0x100) != '\0')) {
      lVar4 = FUN_180602790();
      if (*(int *)(lVar4 + 0x7fc98) == 0) {
        uVar5 = GetTickCount64();
        *(undefined8 *)(param_1 + 0x108) = uVar5;
        *(undefined1 *)(param_1 + 0x100) = 0;
        cVar1 = FUN_18057a5b0(2);
        if (cVar1 != '\0') {
          uVar5 = FUN_18057a310();
          uStack_48 = 0x2eb;
          FUN_18057a4b0(uVar5,2,&UNK_1807ce810,&UNK_1807ce708);
        }
        uVar5 = FUN_1805b76f0(*(undefined8 *)(param_1 + 0x20),auStack_30);
        uVar6 = FUN_1805d32d0();
        iVar2 = FUN_1805f5930(uVar6,uVar5);
        if (0xf < uStack_18) {
          __3_YAXPEAX_Z(auStack_30[0]);
        }
        if (iVar2 == 0) {
          cVar1 = FUN_18057a5b0(2);
          if (cVar1 != '\0') {
            uVar5 = FUN_18057a310();
            uStack_48 = 0x2f3;
            FUN_18057a4b0(uVar5,2,&UNK_1807ce790,&UNK_1807ce708);
          }
        }
        else {
          cVar1 = FUN_18057a5b0(4);
          if (cVar1 != '\0') {
            uVar5 = FUN_18057a310();
            uStack_48 = 0x2f7;
            iStack_40 = iVar2;
            FUN_18057a4b0(uVar5,4,&UNK_1807ce7b8,&UNK_1807ce708);
          }
        }
      }
      else {
        cVar1 = FUN_18057a5b0(1);
        if (cVar1 != '\0') {
          uVar5 = FUN_18057a310();
          uStack_48 = 0x2db;
          FUN_18057a4b0(uVar5,1,&UNK_1807ce7f0,&UNK_1807ce708);
        }
      }
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

