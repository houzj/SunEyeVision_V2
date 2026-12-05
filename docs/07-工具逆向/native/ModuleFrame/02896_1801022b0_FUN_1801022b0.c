
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801022b0(uint *param_1)

{
  uint uVar1;
  int iVar2;
  char *pcVar3;
  char *pcVar4;
  char *_Dst;
  char *pcVar5;
  size_t _Size;
  undefined **ppuVar6;
  undefined1 auStack_68 [32];
  int local_48 [2];
  undefined1 local_40;
  undefined8 local_3f;
  undefined1 local_37;
  ulonglong local_30;
  
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  if ((*param_1 & 0x100) == 0) {
    return *(undefined8 *)(param_1 + 2);
  }
  **(undefined1 **)(param_1 + 4) = 0;
  *param_1 = *param_1 ^ 0x100;
  if (*param_1 != 0) {
    pcVar3 = *(char **)(param_1 + 2);
    _Dst = pcVar3;
    pcVar5 = pcVar3;
    if (pcVar3 < *(char **)(param_1 + 4)) {
      do {
        uVar1 = *param_1 & 2;
        if ((uVar1 == 0) || (*pcVar3 != '\r')) {
          if ((uVar1 != 0) && (*pcVar3 == '\n')) {
            if (pcVar3[1] != '\r') goto LAB_180102351;
            pcVar4 = pcVar3 + 2;
            *_Dst = '\n';
            goto LAB_18010242a;
          }
          if (((*param_1 & 1) == 0) || (*pcVar3 != '&')) {
LAB_180102422:
            *_Dst = *pcVar3;
LAB_180102427:
            pcVar4 = pcVar3 + 1;
            goto LAB_18010242a;
          }
          if (pcVar3[1] != '#') {
            ppuVar6 = &PTR_DAT_18021ad50;
            do {
              iVar2 = strncmp(pcVar3 + 1,*ppuVar6,(longlong)*(int *)(ppuVar6 + 1));
              if ((iVar2 == 0) && (pcVar3[(longlong)*(int *)(ppuVar6 + 1) + 1] == ';')) {
                pcVar5 = _Dst + 1;
                *_Dst = *(char *)((longlong)ppuVar6 + 0xc);
                pcVar4 = pcVar3 + (*(int *)(ppuVar6 + 1) + 2);
                goto LAB_18010242d;
              }
              ppuVar6 = ppuVar6 + 2;
            } while ((longlong)ppuVar6 < 0x18021ada0);
            goto LAB_180102427;
          }
          local_40 = 0;
          local_48[0] = 0;
          local_3f = 0;
          local_37 = 0;
          pcVar4 = (char *)FUN_1801025c0(pcVar3,&local_40,local_48);
          if (pcVar4 == (char *)0x0) goto LAB_180102422;
          _Size = (size_t)local_48[0];
          memcpy(_Dst,&local_40,_Size);
          pcVar5 = _Dst + _Size;
        }
        else {
          if (pcVar3[1] == '\n') {
            pcVar4 = pcVar3 + 2;
            *_Dst = '\n';
          }
          else {
LAB_180102351:
            pcVar4 = pcVar3 + 1;
            *_Dst = '\n';
          }
LAB_18010242a:
          pcVar5 = _Dst + 1;
        }
LAB_18010242d:
        pcVar3 = pcVar4;
        _Dst = pcVar5;
      } while (pcVar4 < *(char **)(param_1 + 4));
    }
    *pcVar5 = '\0';
  }
  if ((*param_1 & 4) != 0) {
    FUN_180102200(param_1);
  }
  *param_1 = *param_1 & 0x200;
  return *(undefined8 *)(param_1 + 2);
}

