// rea decompile_all
// name: FUN_180003340
// address: 0x180003340
// body: available
// range: 0x180003340-0x180003537 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180003340(uint *param_1)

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
  
  local_30 = DAT_18003c000 ^ (ulonglong)auStack_68;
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
            if (pcVar3[1] != '\r') goto LAB_1800033e1;
            pcVar4 = pcVar3 + 2;
            *_Dst = '\n';
            goto LAB_1800034ba;
          }
          if (((*param_1 & 1) == 0) || (*pcVar3 != '&')) {
LAB_1800034b2:
            *_Dst = *pcVar3;
LAB_1800034b7:
            pcVar4 = pcVar3 + 1;
            goto LAB_1800034ba;
          }
          if (pcVar3[1] != '#') {
            ppuVar6 = &PTR_DAT_18002e130;
            do {
              iVar2 = strncmp(pcVar3 + 1,*ppuVar6,(longlong)*(int *)(ppuVar6 + 1));
              if ((iVar2 == 0) && (pcVar3[(longlong)*(int *)(ppuVar6 + 1) + 1] == ';')) {
                pcVar5 = _Dst + 1;
                *_Dst = *(char *)((longlong)ppuVar6 + 0xc);
                pcVar4 = pcVar3 + (*(int *)(ppuVar6 + 1) + 2);
                goto LAB_1800034bd;
              }
              ppuVar6 = ppuVar6 + 2;
            } while ((longlong)ppuVar6 < 0x18002e180);
            goto LAB_1800034b7;
          }
          local_40 = 0;
          local_48[0] = 0;
          local_3f = 0;
          local_37 = 0;
          pcVar4 = (char *)FUN_180003650((longlong)pcVar3,(longlong)&local_40,local_48);
          if (pcVar4 == (char *)0x0) goto LAB_1800034b2;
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
LAB_1800033e1:
            pcVar4 = pcVar3 + 1;
            *_Dst = '\n';
          }
LAB_1800034ba:
          pcVar5 = _Dst + 1;
        }
LAB_1800034bd:
        pcVar3 = pcVar4;
        _Dst = pcVar5;
      } while (pcVar4 < *(char **)(param_1 + 4));
    }
    *pcVar5 = '\0';
  }
  if ((*param_1 & 4) != 0) {
    FUN_180003290((longlong)param_1);
  }
  *param_1 = *param_1 & 0x200;
  return *(undefined8 *)(param_1 + 2);
}

