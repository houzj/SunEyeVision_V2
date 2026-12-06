// rea decompile_all
// name: FUN_18000e110
// address: 0x18000e110
// body: available
// range: 0x18000e110-0x18000e4d1 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18000e110(uint *param_1)

{
  int iVar1;
  longlong lVar2;
  char *pcVar3;
  char *pcVar4;
  undefined1 auStack_88 [32];
  char *local_68;
  char local_60;
  char *local_58;
  int local_50;
  int local_4c;
  undefined **local_48;
  char *local_40;
  undefined4 local_38;
  char local_30 [16];
  ulonglong local_20;
  
  local_20 = DAT_180067000 ^ (ulonglong)auStack_88;
  if ((*param_1 & 0x100) != 0) {
    **(undefined1 **)(param_1 + 4) = 0;
    *param_1 = *param_1 ^ 0x100;
    if (*param_1 != 0) {
      local_58 = *(char **)(param_1 + 2);
      local_68 = *(char **)(param_1 + 2);
      while (local_68 < *(char **)(param_1 + 4)) {
        if (((*param_1 & 2) == 0) || (*local_68 != '\r')) {
          if (((*param_1 & 2) == 0) || (*local_68 != '\n')) {
            if (((*param_1 & 1) == 0) || (*local_68 != '&')) {
              *local_58 = *local_68;
              local_58 = local_58 + 1;
              local_68 = local_68 + 1;
            }
            else if (local_68[1] == '#') {
              local_38 = 10;
              local_30[0] = '\0';
              pcVar3 = local_30;
              for (lVar2 = 9; pcVar3 = pcVar3 + 1, lVar2 != 0; lVar2 = lVar2 + -1) {
                *pcVar3 = '\0';
              }
              local_4c = 0;
              local_40 = (char *)FUN_18000e730((longlong)local_68,(longlong)local_30,&local_4c);
              if (local_40 == (char *)0x0) {
                *local_58 = *local_68;
                local_58 = local_58 + 1;
                local_68 = local_68 + 1;
              }
              else {
                pcVar3 = local_30;
                pcVar4 = local_58;
                for (lVar2 = (longlong)local_4c; lVar2 != 0; lVar2 = lVar2 + -1) {
                  *pcVar4 = *pcVar3;
                  pcVar3 = pcVar3 + 1;
                  pcVar4 = pcVar4 + 1;
                }
                local_58 = local_58 + local_4c;
                local_68 = local_40;
              }
            }
            else {
              local_60 = '\0';
              for (local_50 = 0; local_50 < 5; local_50 = local_50 + 1) {
                local_48 = &PTR_DAT_180056b70 + (longlong)local_50 * 2;
                iVar1 = strncmp(local_68 + 1,*local_48,
                                (longlong)*(int *)(&DAT_180056b78 + (longlong)local_50 * 0x10));
                if ((iVar1 == 0) && (local_68[(longlong)*(int *)(local_48 + 1) + 1] == ';')) {
                  *local_58 = *(char *)((longlong)local_48 + 0xc);
                  local_58 = local_58 + 1;
                  local_68 = local_68 + (*(int *)(local_48 + 1) + 2);
                  local_60 = '\x01';
                  break;
                }
              }
              if (local_60 == '\0') {
                local_58 = local_58 + 1;
                local_68 = local_68 + 1;
              }
            }
          }
          else {
            if (local_68[1] == '\r') {
              local_68 = local_68 + 2;
            }
            else {
              local_68 = local_68 + 1;
            }
            *local_58 = '\n';
            local_58 = local_58 + 1;
          }
        }
        else {
          if (local_68[1] == '\n') {
            local_68 = local_68 + 2;
          }
          else {
            local_68 = local_68 + 1;
          }
          *local_58 = '\n';
          local_58 = local_58 + 1;
        }
      }
      *local_58 = '\0';
    }
    if ((*param_1 & 4) != 0) {
      FUN_18000e030((longlong)param_1);
    }
    *param_1 = *param_1 & 0x200;
  }
  return *(undefined8 *)(param_1 + 2);
}

