
void FUN_180104cd0(longlong param_1,uint param_2)

{
  int iVar1;
  void *_Dst;
  longlong lVar2;
  ulonglong uVar3;
  
  if (0 < (int)param_2) {
    uVar3 = (ulonglong)param_2;
    do {
      if (*(FILE **)(param_1 + 0x78) == (FILE *)0x0) {
        iVar1 = *(int *)(param_1 + 0x130) + 4;
        if (*(int *)(param_1 + 300) < iVar1) {
          iVar1 = iVar1 * 2;
          _Dst = operator_new((longlong)iVar1);
          memcpy(_Dst,*(void **)(param_1 + 0x110),(longlong)*(int *)(param_1 + 0x130));
          if (*(void **)(param_1 + 0x110) != (void *)(param_1 + 0x118)) {
            operator_delete__(*(void **)(param_1 + 0x110));
          }
          *(void **)(param_1 + 0x110) = _Dst;
          *(int *)(param_1 + 300) = iVar1;
        }
        lVar2 = (longlong)*(int *)(param_1 + 0x130) + *(longlong *)(param_1 + 0x110);
        *(int *)(param_1 + 0x130) = *(int *)(param_1 + 0x130) + 4;
        *(undefined4 *)(lVar2 + -1) = DAT_18022fe48;
        *(undefined1 *)(lVar2 + 3) = 0;
      }
      else {
        fwrite(&DAT_18022fe48,1,4,*(FILE **)(param_1 + 0x78));
      }
      uVar3 = uVar3 - 1;
    } while (uVar3 != 0);
  }
  return;
}

